namespace TaskYonetimSistemi.Models
{
    // abstract: Bu sınıftan doğrudan nesne üretilemez, sadece miras alınır.
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public bool SilindiMi { get; set; } = false;
    }
}