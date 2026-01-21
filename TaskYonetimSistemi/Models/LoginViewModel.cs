using System.ComponentModel.DataAnnotations;

namespace TaskYonetimSistemi.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email Adı Zorunludur")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre Zorunludur")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
