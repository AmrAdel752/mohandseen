using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.Reviews
{
    public class ReviewInput
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "من فضلك اختر تقييم من 1 إلى 5.")]
        [Range(1, 5, ErrorMessage = "التقييم لازم يكون بين 1 و 5.")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "التعليق طويل جدًا (١٠٠٠ حرف كحد أقصى).")]
        [Display(Name = "تعليقك")]
        public string? Comment { get; set; }
    }
}
