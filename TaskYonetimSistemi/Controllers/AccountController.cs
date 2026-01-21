using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskYonetimSistemi.Data; // AppUser burada
using TaskYonetimSistemi.Models; // ViewModel'ler burada

namespace TaskYonetimSistemi.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        // Dependency Injection ile Identity servislerini alıyoruz
        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // 1. KAYIT OLMA (GET) - Sayfayı Göster
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // 2. KAYIT OLMA (POST) - İşlemi Yap
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUser
                {
                    UserName = model.Email, // Kullanıcı adı olarak Email kullanıyoruz
                    Email = model.Email,
                    Ad = model.Ad,
                    Soyad = model.Soyad
                };

                // Kullanıcıyı oluştur (Şifreyi otomatik hash'ler)
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Personel");

                    // Kayıt başarılıysa hemen giriş yaptır ve ana sayfaya at
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                // Hata varsa (örn: Şifre çok basit) ekrana yazdır
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        // 3. GİRİŞ YAPMA (GET)
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // 4. GİRİŞ YAPMA (POST)
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Giriş işlemini dene
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Email veya şifre hatalı.");
            }
            return View(model);
        }

        // 5. ÇIKIŞ YAPMA
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        // 6. YETKİSİZ GİRİŞ SAYFASI
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}