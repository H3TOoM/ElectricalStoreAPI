using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricalStoreAPI.Data.Models
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled,
        Refunded
    }

    public enum PaymentStatus
    {
        Pending,
        Authorized,
        Paid,
        PartiallyRefunded,
        Refunded,
        Voided,
        Failed
    }

    public enum PaymentMethod
    {
        CreditCard,
        DebitCard,
        PayPal,
        BankTransfer,
        CashOnDelivery
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; }

        // Foreign keys
        [Required]
        public int UserId { get; set; }
        
        public int? BillingAddressId { get; set; }
        public int? ShippingAddressId { get; set; }

        // Order details
        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        
        [Required]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        
        [Required]
        public PaymentMethod PaymentMethod { get; set; }

        [StringLength(100)]
        public string PaymentTransactionId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OrderTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
        
        [ForeignKey("BillingAddressId")]
        public virtual Address BillingAddress { get; set; }
        
        [ForeignKey("ShippingAddressId")]
        public virtual Address ShippingAddress { get; set; }
        
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        // Calculated properties (not mapped to database)
        [NotMapped]
        public decimal SubTotal => OrderTotal - ShippingCost - TaxAmount + DiscountAmount;
        
        [NotMapped]
        public int TotalItems => OrderItems?.Sum(item => item.Quantity) ?? 0;
    }
}
