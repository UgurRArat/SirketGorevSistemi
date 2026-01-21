using Microsoft.AspNetCore.Identity;

namespace TaskYonetimSistemi.Data
{
    public class AppUser : IdentityUser
    {
        // IdentityUser'dan miras alıyoruz. Böylece Username, Email, Password gibi alanlar otomatik geliyor.

        public string Ad { get; set; }
        public string Soyad { get; set; }
    }
}
