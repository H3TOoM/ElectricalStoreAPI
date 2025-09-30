using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricalStoreAPI.Data.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        // Foreign keys
        [Required]
        public int OrderId { get; set; }
        
        [Required]
        public int ProductId { get; set; }

        // Item details
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal? DiscountAmount { get; set; }

        [StringLength(200)]
        public string ProductName { get; set; }

        [StringLength(100)]
        public string ProductSku { get; set; }

        // Navigation properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        // Calculated properties (not mapped to database)
        [NotMapped]
        public decimal TotalPrice => (UnitPrice - (DiscountAmount ?? 0)) * Quantity;
        
        [NotMapped]
        public decimal OriginalTotalPrice => UnitPrice * Quantity;
    }
}
