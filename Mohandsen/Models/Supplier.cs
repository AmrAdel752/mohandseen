using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mohandsen.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public int SupplierPhone { get; set; }

        [ForeignKey("Empolyee")]
        public int EmployeeId { get; set; }

    }
}
