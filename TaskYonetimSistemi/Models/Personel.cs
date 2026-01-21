namespace TaskYonetimSistemi.Models
{
    public class Personel : BaseEntity  // BaseEntity'den Id ve Tarih'i miras aldık
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }

        // Bir personelin birden çok görevi olabilir
        public List<Gorev> Gorevler { get; set; }
    }
}