namespace TaskYonetimSistemi.Models
{
    public class Gorev : BaseEntity
    {
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string Durum { get; set; } // "Yapılacak", "Bitti" vb.

        // Bir görev tek bir personele aittir
        public int PersonelId { get; set; }
        public Personel Personel { get; set; }
    }
}