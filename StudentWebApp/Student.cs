using System.ComponentModel.DataAnnotations;

namespace StudentWebApp.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = "";

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Specialty { get; set; } = "";

        public string? ProfileImagePath { get; set; }
    }
}