using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Employee_API.Models
{
    public class Employees
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required(ErrorMessage ="Enter a Name")]
        public string? EmployeeName { get; set; }
        [Required(ErrorMessage ="Enter a City")]
        [MinLength(3,ErrorMessage ="Min 3 Char")]
        public string? City { get; set; }

    }
}
