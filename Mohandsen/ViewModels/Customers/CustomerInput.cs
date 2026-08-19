using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.Customers
{
    public class CustomerInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(120)]
        [Display(Name = "الاسم")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(250)]
        [Display(Name = "العنوان")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress]
        [StringLength(256)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        [Display(Name = "رقم الموظف المسؤول")]
        public int EmployeeId { get; set; }
    }
}
