using StudentWebApp.Models;

namespace StudentWebApp.ViewModels
{
    public class StudentIndexViewModel
    {
        public List<Student> Students { get; set; } = new();

        public string? SearchString { get; set; }

        public int PageNumber { get; set; } = 1;

        public int TotalPages { get; set; }
    }
}