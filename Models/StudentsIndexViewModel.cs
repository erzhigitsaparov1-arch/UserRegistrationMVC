
namespace UserRegistrationMVC.Models
{
    public class StudentsIndexViewModel
    {
        public List<Student> Students { get; set; } = new();

        public string? SearchString { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }

        public int TotalCount { get; set; }

        public bool HasPreviousPage => PageNumber > 1;

        public bool HasNextPage => PageNumber < TotalPages;
    }
}
