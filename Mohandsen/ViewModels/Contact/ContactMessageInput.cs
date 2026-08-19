using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.Contact
{
    public class ContactMessageInput
    {
        [Required(ErrorMessage = "من فضلك اكتب اسمك.")]
        [StringLength(150)]
        [Display(Name = "الاسم")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "من فضلك اكتب بريدك الإلكتروني.")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صحيح.")]
        [StringLength(200)]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        [Phone(ErrorMessage = "رقم الهاتف غير صحيح.")]
        [Display(Name = "رقم الهاتف")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "من فضلك اكتب موضوع الرسالة.")]
        [StringLength(150)]
        [Display(Name = "الموضوع")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "من فضلك اكتب رسالتك.")]
        [StringLength(2000)]
        [Display(Name = "الرسالة")]
        public string Message { get; set; } = string.Empty;
    }
}
