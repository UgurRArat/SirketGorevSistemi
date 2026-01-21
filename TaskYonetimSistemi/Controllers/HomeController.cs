using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskYonetimSistemi.Data;
using TaskYonetimSistemi.Models;
using System.Linq;
using ClosedXML.Excel;
using System.IO;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Spreadsheet;


namespace TaskYonetimSistemi.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UygulamaDbContext _context;

        public HomeController(UygulamaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {

            // veritabanýndan gerçeksayýlarý çekiyoruz LINQ verilerini
            var model = new DashboardViewModel
            {
                ToplamPersonel = _context.Personeller.Count(),
                ToplamGorev = _context.Personeller.Count(),

                // durumu tamamlandý olmaynlarý say 
                AktifGorevSayisi = _context.Gorevler.Count(x => x.Durum != "Tamamlandi" && x.Durum != "Tamamlandý"),

                // durumu tamamlandý olanlarý say
                TamamlananGorevSayisi = _context.Gorevler.Count(x => x.Durum == "Tamamlandi" || x.Durum == "Tamamlandý")

            };

            return View(model);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult RaporIndir()
        {
            using (var workbook = new XLWorkbook())
            {
                var ws1 = workbook.Worksheets.Add("Personel Listesi");

                //BAÞLIKLAR (HEADER)
                ws1.Cell(1, 1).Value = "ID";
                ws1.Cell(1, 2).Value = "Ad";
                ws1.Cell(1, 3).Value = "Soyad";
                ws1.Cell(1, 4).Value = "Email";
                ws1.Cell(1, 5).Value = "Katýlma Tarihi";

                // Baþlýklarý Kalýn Yap ve Arka Plan Rengi Ver
                var baslikAraligi1 = ws1.Range("A1:E1");
                baslikAraligi1.Style.Font.Bold = true;
                baslikAraligi1.Style.Fill.BackgroundColor = XLColor.LightBlue;

                // --- OPTÝMÝZASYON BURADA ---
                // AsNoTracking(): Deðiþiklik takibini kapatýr (RAM tasarrufu)
                // Select(): Sadece ihtiyacýmýz olan sütunlarý çeker (Veri trafiði tasarrufu)
                var personeller = _context.Personeller
                    .AsNoTracking()
                    .Select(p => new
                    {
                        p.Id,
                        p.Ad,
                        p.Soyad,
                        p.Email,
                        p.OlusturmaTarihi
                    })
                    .ToList();

                int satir1 = 2;
                foreach(var p in personeller)
                {
                    ws1.Cell(satir1,1).Value = p.Id;
                    ws1.Cell(satir1,2).Value = p.Ad;
                    ws1.Cell(satir1,3).Value= p.Soyad;
                    ws1.Cell(satir1,4).Value= p.Email;
                    ws1.Cell(satir1,5).Value=p.OlusturmaTarihi;
                    satir1++;
                }
                // AdjustToContents kodu hücre satýr veya sütün boyutunu otomatik ayarla
                ws1.Columns().AdjustToContents();


                // Görev listesi

                var ws2 = workbook.Worksheets.Add("Görev Listesi");

                ws2.Cell(1, 1).Value = "Görev Baslýðý";
                ws2.Cell(1, 2).Value = "Açýklama";
                ws2.Cell(1, 3).Value = "Durum";
                ws2.Cell(1, 4).Value = "Atanan Personel";

                var baslikAraligi2 = ws2.Range("A1:D1");
                baslikAraligi2.Style.Font.Bold = true;
                baslikAraligi2.Style.Fill.BackgroundColor = XLColor.Orange;

                var gorevler = _context.Gorevler
                    .AsNoTracking()
                    .Include(x => x.Personel)
                    .Select(g => new
                    {
                        g.Baslik,
                        g.Aciklama,
                        g.Durum,
                        // Null kontrolünü burada yapmak zor, o yüzden Personel nesnesini alýyoruz
                        // Ama sadece Ad ve Soyad'ý anonim tiple de alabilirdik.
                        PersonelAd = g.Personel != null ? g.Personel.Ad : "",
                        PersonelSoyad = g.Personel != null ? g.Personel.Soyad : ""
                    })
                    .ToList();
                int satir2 = 2;
                foreach (var g in gorevler)
                {
                    ws2.Cell(satir2, 1).Value = g.Baslik;
                    ws2.Cell(satir2, 2).Value = g.Aciklama;

                    // Durum Türkçeleþtirme
                    string durumTr = g.Durum;
                    if (g.Durum == "Tamamlandi") durumTr = "Tamamlandý";
                    if (g.Durum == "DevamEdiyor") durumTr = "Devam Ediyor";

                    ws2.Cell(satir2, 3).Value = durumTr;

                    // Personel Bilgisi
                    if (!string.IsNullOrEmpty(g.PersonelAd))
                    {
                        ws2.Cell(satir2, 4).Value = g.PersonelAd + " " + g.PersonelSoyad;
                    }
                    else
                    {
                        ws2.Cell(satir2, 4).Value = "Atanmamýþ";
                    }
                    satir2++;
                }
                ws2.Columns().AdjustToContents();

                // ========================================================
                // ÝNDÝRME ÝÞLEMÝ
                // ========================================================
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();
                    string dosyaAdi = $"Sirket_Raporu_{DateTime.Now:dd.MM.yyyy_HHmm}.xlsx";

                    return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", dosyaAdi);
                }

            } 
        }

        public IActionResult RaporOnizleme()
        {
            // Verileri AsNoTracking ile (Performanslý) çekiyoruz
            var model = new RaporOnizlemeModel
            {
                Personeller = _context.Personeller.AsNoTracking().ToList(),
                Gorevler = _context.Gorevler.AsNoTracking().Include(x => x.Personel).ToList()
            };

            // Bu veriyi bir PartialView (Yarým Sayfa) olarak döndürüyoruz
            return PartialView("_RaporOnizlemePartial", model);
        }

    }
}
