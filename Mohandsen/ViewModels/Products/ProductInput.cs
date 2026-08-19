using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Mohandsen.ViewModels.Products
{
    public class ProductInput
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(150)]
        [Display(Name = "اسم المنتج")]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000000, ErrorMessage = "السعر لازم يكون رقم صحيح")]
        [Display(Name = "السعر (اختياري)")]
        public decimal Price { get; set; }

        [Display(Name = "الوحدة")]
        [StringLength(50)]
        public string? Unit { get; set; }

        [Required(ErrorMessage = "اختار قسم المنتج")]
        [Display(Name = "القسم")]
        public int? CategoryId { get; set; }

        [StringLength(500)]
        [Display(Name = "الوصف")]
        public string? Description { get; set; }

        [StringLength(300)]
        [Display(Name = "وسوم قصيرة (افصل بينها بفاصلة)")]
        public string? Tags { get; set; }

        [Display(Name = "منتج مميز")]
        public bool IsFeatured { get; set; }

        [Display(Name = "صورة المنتج")]
        public IFormFile? Image { get; set; }

        public string? ExistingImagePath { get; set; }
    }
}
