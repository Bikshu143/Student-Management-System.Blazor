using System.ComponentModel.DataAnnotations;

namespace StudMngSystem.Api.Data
{
    public class Department
    {

        [Key]
        public int Id { get; set; }

       [Required(ErrorMessage ="Department Name required")]
        public string DepartmentName { get; set; }

     [Required(ErrorMessage = "Department details required")]
        public string DepartmentDetails { get; set; }
    }
}
