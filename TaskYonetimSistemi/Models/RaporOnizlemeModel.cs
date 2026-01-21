using System.Collections.Generic;

namespace TaskYonetimSistemi.Models
{
    public class RaporOnizlemeModel
    {
        public List<Personel> Personeller { get; set; }
        public List<Gorev> Gorevler { get; set; }
    }
}