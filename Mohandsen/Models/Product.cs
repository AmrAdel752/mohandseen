using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mohandsen.Models
{
    public class Product
    {
        [Key]
        [Required]
        public int productId { get; set; }

        public string productName { get; set; } = string.Empty;

        public int productPrice { get; set; }

        [ForeignKey("Customer")]
        public int cutomerid { get; set; }

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [StringLength(50)]
        public string? Unit { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
