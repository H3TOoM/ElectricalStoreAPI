using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricalStoreAPI.Data.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue)]
        public decimal? DiscountPrice { get; set; }

        [StringLength(50)]
        public string SKU { get; set; }

        [StringLength(100)]
        public string Brand { get; set; }

        [StringLength(50)]
        public string Model { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int MinStockThreshold { get; set; } = 5;

        [StringLength(255)]
        public string ImageUrl { get; set; }

        [Range(0, 5)]
        public double? AverageRating { get; set; }

        [Range(0, int.MaxValue)]
        public int ReviewCount { get; set; } = 0;

        // Foreign key
        public int CategoryId { get; set; }
        
        // Navigation properties
        public virtual Category Category { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }

        // Specifications (could be moved to a separate table for complex specifications)
        [StringLength(100)]
        public string Color { get; set; }
        
        [StringLength(50)]
        public string Weight { get; set; }
        
        [StringLength(100)]
        public string Dimensions { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;
    }
}
