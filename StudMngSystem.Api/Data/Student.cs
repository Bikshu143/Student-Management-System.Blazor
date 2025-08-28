using System.ComponentModel.DataAnnotations;

namespace StudMngSystem.Api.Data
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Student Name required")]
        public string StudName { get; set; }
        [Required(ErrorMessage = "Student Gender required")]
        public string Gender { get; set; }
        [Required(ErrorMessage = "Student Phone number required")]
        [Range(1000000000, 9999999999, ErrorMessage = "Phone must be between 10 and 11 digits.")]
        public decimal Phone { get; set; }
        [Required(ErrorMessage = "Student Address required")]
        public string Address { get; set; }
        [Required(ErrorMessage = "Student City required")]
        public string City { get; set; }
        [Required(ErrorMessage = "DepartmentName required")]
        public string DepartmentName { get; set; }
    }
}
