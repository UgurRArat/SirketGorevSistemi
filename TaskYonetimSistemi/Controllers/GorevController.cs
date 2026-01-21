using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Include metodu için gerekli!
using Microsoft.AspNetCore.Mvc.Rendering; // Dropdown (SelectListItem) için gerekli!
using TaskYonetimSistemi.Data;
using TaskYonetimSistemi.Models;
using Microsoft.AspNetCore.Authorization;

namespace TaskYonetimSistemi.Controllers
{
    [Authorize]
    public class GorevController : Controller
    {
        private readonly UygulamaDbContext _context;

        public GorevController(UygulamaDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string arama , string durum , int sayfa =1)
        {
            // 1. Temel Sorgu (Henüz veritabanına gitmedik, sadece cümleyi kuruyoruz)
            var sorgu = _context.Gorevler.Include(x => x.Personel).AsQueryable();

            // 2. Arama Filtresi (Eğer arama kutusu doluysa)
            if(!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(x => x.Baslik.Contains(arama) || x.Aciklama.Contains(arama));
            }

            // 3. Durum Filtresi (Dropdown'dan seçildiyse)
            if(!string.IsNullOrEmpty(durum))
            {
                sorgu = sorgu.Where(x => x.Durum == durum);
            }

            // sayfalama ayarı
            int SayfaBasinaKayit = 5; // sayfada 5 adet görünsün
            int ToplamKayit = sorgu.Count();
            // toplam sayfa bul
            int toplamSayfa = (int)Math.Ceiling((double)ToplamKayit / SayfaBasinaKayit);

            // Sayfa numarası hatalı gelirse düzelt
            sayfa = sayfa < 1 ? 1 : sayfa;
            sayfa = sayfa > toplamSayfa && toplamSayfa > 0 ? toplamSayfa : sayfa;

            // 5. Veriyi Çek (SQL'e giden asıl komut burası)
            // Skip: Öncekileri atla, Take: Sonrakileri al
            var veriler = sorgu.Skip((sayfa - 1) * SayfaBasinaKayit)
                               .Take(SayfaBasinaKayit)
                               .ToList();

            // 6. View'a Bilgi Taşı (Sayfalama butonları için lazım)
            ViewBag.ToplamSayfa = toplamSayfa;
            ViewBag.SuankiSayfa = sayfa;
            ViewBag.Aranan = arama; // Arama kutusunda yazı silinmesin diye geri gönderiyoruz
            ViewBag.SecilenDurum = durum;

            return View(veriler);


        }

        // ekleme sayfası 
        [HttpGet]
        public IActionResult Create()
        {

            // Dropdown (Seçim Kutusu) İçini Doldurma:
            // Kullanıcıya Personel seçtireceğiz. Veritabanından personelleri çekip,
            // "Value" (Arka planda tutulacak ID) ve "Text" (Görünecek İsim) olarak paketliyoruz.

            ViewBag.Personeller = new SelectList(_context.Personeller.ToList(), "Id", "Ad");

            return View();
        }

        [HttpPost]
        public IActionResult Create(Gorev gorev)
        {
            // Veriyi kaydet
            _context.Gorevler.Add(gorev);
            _context.SaveChanges();

            // ... SaveChanges() satırından sonra:
            TempData["Hata"] = "Görev kaydedildi."; 

            return RedirectToAction("Index");
        }

        // GET: Düzenleme Sayfasını Aç (Veriyi Getir)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {

            // ID gelmediyse veya 0 ise hata dön
            if (id == 0)
            {
                return NotFound();
            }
            // veritabanından 0 idli personeli bul

            var gorev = _context.Gorevler.Find(id);

            // eğer personel yoksa hata dön

            if (gorev == null)
            {
                return NotFound();
            }


            ViewBag.Personeller = new SelectList(_context.Personeller.ToList(), "Id", "Ad", gorev.PersonelId);

            // bulunana personeli sayfaya gönder form dolsun diye

            return View(gorev);


        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(Gorev gorev)
        {
            //veritabanındaki eski kaydı gğüncelle
            _context.Gorevler.Update(gorev);
            _context.SaveChanges();

            // ... SaveChanges() satırından sonra:
            TempData["Hata"] = "Görev kaydı güncellendi kaydı silindi."; 

            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var personel = _context.Personeller.Find(id);
            if (personel == null) return NotFound();

            // Bulduysa direkt sil ve geri dön (Onay sayfasına gitme)
            _context.Personeller.Remove(personel);
            _context.SaveChanges();

            TempData["Hata"] = "Kayıt başarıyla silindi."; // SweetAlert için mesaj
            return RedirectToAction(nameof(Index));
        }

        // gerçelten silme işlemi
        // ActionName("Delete") dememizin sebebi: c# da aynı isimde ve aynı paremetrede iki metot almaz
        // O yüzden metodun adı DeleteConfirmed ama dışarıya "Delete" gibi davranacak.
        [Authorize(Roles ="Admin")]
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var gorev = _context.Gorevler.Find(id);
            if (gorev != null)
            {
                _context.Gorevler.Remove(gorev);
                _context.SaveChanges();
                // ... SaveChanges() satırından sonra:
                TempData["Hata"] = "Görev kaydı silindi."; // Silme işlemi için kırmızı (Hata) stili veya Success kullanabilirsin.
            }
            return RedirectToAction("Index");
        }

    }
}
