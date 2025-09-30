using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricalStoreAPI.Data.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        // Foreign key
        [Required]
        public int UserId { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        // Calculated properties (not mapped to database)
        [NotMapped]
        public decimal TotalPrice
        {
            get
            {
                decimal total = 0;
                if (CartItems != null)
                {
                    foreach (var item in CartItems)
                    {
                        total += (item.Product?.DiscountPrice ?? item.Product?.Price ?? 0) * item.Quantity;
                    }
                }
                return total;
            }
        }

        [NotMapped]
        public int TotalItems
        {
            get
            {
                return CartItems?.Sum(item => item.Quantity) ?? 0;
            }
        }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
