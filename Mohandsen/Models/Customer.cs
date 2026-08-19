using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mohandsen.Models
{
    public class Customer
    {
        [Key]
        [Required]
        public int cutomerid { get; set; }
        public string cutomerName { get; set; } = string.Empty;
        public string cutomerAddress { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        [ForeignKey("Empolyee")]
        public int EmployeeId { get; set; }
    }
}
