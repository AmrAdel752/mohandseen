using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.Customers
{
    public class CustomerInput
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int EmployeeId { get; set; }
    }
}
