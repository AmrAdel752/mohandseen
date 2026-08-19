using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.Categories
{
    public class CategoryInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")]
        [StringLength(100)]
        [Display(Name = "اسم القسم")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        [StringLength(60)]
        [Display(Name = "أيقونة (Font Awesome class)")]
        public string? IconClass { get; set; }

        [Display(Name = "ترتيب العرض")]
        public int SortOrder { get; set; }
    }
}
