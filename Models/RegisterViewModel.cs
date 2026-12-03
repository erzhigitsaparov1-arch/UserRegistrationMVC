using System.ComponentModel.DataAnnotations;

namespace UserRegistrationMVC.Models
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Атыңызды енгізіңіз")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Тегіңізді енгізіңіз")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email енгізіңіз")]
        [EmailAddress(ErrorMessage = "Email форматы дұрыс емес")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Құпиясөзді енгізіңіз")]
        [MinLength(8, ErrorMessage = "Құпиясөз кемінде 8 таңбадан тұруы керек")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Құпиясөзді растаңыз")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Құпиясөздер сәйкес емес")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
