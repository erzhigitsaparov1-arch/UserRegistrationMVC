using System.ComponentModel.DataAnnotations;

namespace UserRegistrationMVC.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Атыңызды енгізіңіз")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email енгізіңіз")]
        [EmailAddress(ErrorMessage = "Email дұрыс емес")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Құпиясөз енгізіңіз")]
        [StringLength(20, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Compare("Password", ErrorMessage = "Құпиясөздер сәйкес емес")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Range(18, 60, ErrorMessage = "Жас 18 бен 60 арасында болуы керек")]
        public int Age { get; set; }
    }
}