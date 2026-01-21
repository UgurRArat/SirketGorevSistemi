using Microsoft.AspNetCore.Identity;
using TaskYonetimSistemi.Data;

namespace TaskYonetimSistemi.Data
{
    public static class RoleSeeder
    {
        public static async Task RolleriOlustur(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

            string[] rolIsimleri = { "Admin", "Personel" };

            // 1. Rolleri Kontrol Et, Yoksa Ekle
            foreach (var rol in rolIsimleri)
            {
                var rolVarMi = await roleManager.RoleExistsAsync(rol);
                if (!rolVarMi)
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            // 2. Varsayılan Bir Admin Kullanıcısı Oluştur (Opsiyonel ama test için harika)
            var adminUser = await userManager.FindByEmailAsync("admin@sirket.com");
            if (adminUser == null)
            {
                var yeniAdmin = new AppUser
                {
                    UserName = "admin@sirket.com",
                    Email = "admin@sirket.com",
                    Ad = "Sistem",
                    Soyad = "Yöneticisi",
                    EmailConfirmed = true
                };

                // Şifre: Admin123!
                await userManager.CreateAsync(yeniAdmin, "Admin123!");
                await userManager.AddToRoleAsync(yeniAdmin, "Admin");
            }
        }
    }
}