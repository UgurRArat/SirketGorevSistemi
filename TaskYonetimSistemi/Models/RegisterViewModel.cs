using System.ComponentModel.DataAnnotations;

namespace TaskYonetimSistemi.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad Alanı Zorunludur")]
        public string Ad { get; set; }


        [Required(ErrorMessage = "Soyad Alanı Zorunludur")]
        public string Soyad { get; set; }


        [Required(ErrorMessage = "Email Adı Zorunludur")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre Zorunludur")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Şifreler uyuşmuyor.")]
        public string ConfirmPassword { get; set; }
    }
}
