using System.ComponentModel.DataAnnotations;

namespace Mohandsen.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>Font Awesome class, e.g. "fa-solid fa-trowel", shown on category chips/cards.</summary>
        [StringLength(60)]
        public string? IconClass { get; set; }

        public int SortOrder { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
