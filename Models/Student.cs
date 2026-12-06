
using System.ComponentModel.DataAnnotations;

namespace UserRegistrationMVC.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Атыңызды енгізіңіз")]
        [StringLength(50)]
        [Display(Name = "Аты")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Тегіңізді енгізіңіз")]
        [StringLength(50)]
        [Display(Name = "Тегі")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Мамандықты енгізіңіз")]
        [StringLength(100)]
        [Display(Name = "Мамандығы")]
        public string Specialty { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email енгізіңіз")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Профиль суреті")]
        public string? ProfileImagePath { get; set; }
    }
}
