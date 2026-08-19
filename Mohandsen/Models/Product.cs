using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mohandsen.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [StringLength(50)]
        public string? Unit { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>Web-relative path under wwwroot, e.g. "/img/products/xxxx.webp".</summary>
        [StringLength(300)]
        public string? ImagePath { get; set; }

        /// <summary>Comma separated short badges shown on the catalog card (brand names, variants, ...).</summary>
        [StringLength(300)]
        public string? Tags { get; set; }

        public bool IsFeatured { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public IEnumerable<string> TagList =>
            string.IsNullOrWhiteSpace(Tags)
                ? Enumerable.Empty<string>()
                : Tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
