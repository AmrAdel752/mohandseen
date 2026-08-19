using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.QuoteRequests
{
    public class CreateQuoteRequestInput
    {
        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(120)]
        [Display(Name = "الاسم بالكامل")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "عنوان التوصيل مطلوب")]
        [StringLength(250)]
        [Display(Name = "عنوان التوصيل")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح")]
        [StringLength(30)]
        [Display(Name = "رقم الهاتف")]
        public string ContactPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح")]
        [StringLength(256)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "اسم المادة مطلوب")]
        [StringLength(150)]
        [Display(Name = "المادة المطلوبة")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0.01, 999999, ErrorMessage = "أدخل كمية صحيحة")]
        [Display(Name = "الكمية")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "الوحدة مطلوبة")]
        [StringLength(50)]
        [Display(Name = "الوحدة")]
        public string Unit { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "شروط الدفع المفضلة")]
        public string? PayTerms { get; set; }

        [StringLength(1000)]
        [Display(Name = "ملاحظات إضافية")]
        public string? Notes { get; set; }
    }
}
