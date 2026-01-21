using Microsoft.AspNetCore.Mvc;
using TaskYonetimSistemi.Data;
using TaskYonetimSistemi.Models;
using System.Linq;
using System.Reflection.PortableExecutable;
using Microsoft.AspNetCore.Authorization;

namespace TaskYonetimSistemi.Controllers
{
    [Authorize]
    public class PersonelController : Controller
    {
        // veritabanı bağlantısını tuatacak değişken (encapsulation)
        private readonly UygulamaDbContext _context;

        // constructor (yapıcı metot) 
        // uygulama başlayınca otomatik veri tabanına entegre edicek

        public PersonelController(UygulamaDbContext context)
        {
            _context = context;
        }

        // Index metodunu bununla değiştir:
        public IActionResult Index(string arama, int sayfa = 1)
        {
            // 1. Temel Sorgu
            var sorgu = _context.Personeller.AsQueryable();

            // 2. Arama Filtresi (Ad, Soyad veya Email içinde arar)
            if (!string.IsNullOrEmpty(arama))
            {
                sorgu = sorgu.Where(x => x.Ad.Contains(arama) ||
                                         x.Soyad.Contains(arama) ||
                                         x.Email.Contains(arama));
            }

            // 3. Sayfalama Ayarları
            int sayfaBasiKayit = 5; // Sayfa başına kaç personel?
            int toplamKayit = sorgu.Count();
            int toplamSayfa = (int)Math.Ceiling((double)toplamKayit / sayfaBasiKayit);

            // Hatalı sayfa girişi kontrolü
            sayfa = sayfa < 1 ? 1 : sayfa;
            sayfa = sayfa > toplamSayfa && toplamSayfa > 0 ? toplamSayfa : sayfa;

            // 4. Veriyi Çek
            var veriler = sorgu.Skip((sayfa - 1) * sayfaBasiKayit)
                               .Take(sayfaBasiKayit)
                               .ToList();

            // 5. View'a Bilgi Taşı
            ViewBag.ToplamSayfa = toplamSayfa;
            ViewBag.SuankiSayfa = sayfa;
            ViewBag.Aranan = arama;

            return View(veriler);
        }
        // GET: ekleme sayfasını göster
        // Kullanıcı "/Personel/Create" adresine gidince bu çalışır.
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Personel personel)
        {
            // veri tabanını ekle 
            _context.Personeller.Add(personel);

            // değişiklikleri onayla (SQL'e "Insert into..." komutunu gönderir)
            _context.SaveChanges();

            TempData["Basari"] = "Personel başarıyla eklendi!";

            return RedirectToAction("Index");
        }



        // GET: Düzenleme Sayfasını Aç (Veriyi Getir)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {

            // ID gelmediyse veya 0 ise hata dön
            if(id == 0)
            {
                return NotFound();
            }
            // veritabanından 0 idli personeli bul

            var personel = _context.Personeller.Find(id);

            // eğer personel yoksa hata dön

            if(personel == null)
            {
                return NotFound();
            }

            // bulunana personeli sayfaya gönder form dolsun diye

            return View(personel);

            
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Edit(Personel personel)
        {
            //veritabanındaki eski kaydı gğüncelle
            _context.Personeller.Update(personel);
            _context.SaveChanges();

            // ... SaveChanges() satırından sonra:
            TempData["Basari"] = "Personel bilgileri güncellendi!";
            return RedirectToAction();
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
            var personel = _context.Personeller.Find(id);
            if (personel  != null)
            {
                _context.Personeller.Remove(personel);
                _context.SaveChanges();
                // ... SaveChanges() satırından sonra:
                TempData["Hata"] = "Personel kaydı silindi."; // Silme işlemi için kırmızı (Hata) stili veya Success kullanabilirsin.
            }
            return RedirectToAction("Index");
        }
    }
}
