
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TaskYonetimSistemi.Models;

namespace TaskYonetimSistemi.Data
{

    // DbContext Sınıfını miras alıyoruz(Interface)
    // bu sayede veri tabanını yeteneklerine sahip oluyoruz
    public class UygulamaDbContext : IdentityDbContext<AppUser>
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) : base(options)
        {
        }

        // C# tarafındaki Personel sınıfı SQL de personeller tablosu olsun
        public DbSet<Personel> Personeller { get; set; }

        // C# tarafındaki görev sınıfı Sqlde görevler tablosu olsun
        public DbSet<Gorev> Gorevler { get; set; }
    }
}
