using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestCoreApp.Models
{
    public class Empolyee
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required]
        public string? EmployeeName { get; set; }
        [Required]
        public string? EmployeePhone { get; set; }
        public string? EmployeeEmail { get; set; }
        public int? EmployeeAge { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? EmployeeSalary { get; set; }
    }
}
