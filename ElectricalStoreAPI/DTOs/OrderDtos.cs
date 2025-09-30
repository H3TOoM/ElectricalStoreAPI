using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ElectricalStoreAPI.DTOs
{
    public class OrderDto : BaseDto
    {
        public string OrderNumber { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int? BillingAddressId { get; set; }
        public int? ShippingAddressId { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentTransactionId { get; set; }
        public decimal OrderTotal { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Notes { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new List<OrderItemDto>();
        public AddressDto BillingAddress { get; set; }
        public AddressDto ShippingAddress { get; set; }
        public int TotalItems { get; set; }
    }

    public class OrderItemDto
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
        public string ProductSku { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal TotalPrice => (UnitPrice - (DiscountAmount ?? 0)) * Quantity;
    }

    public class OrderCreateDto
    {
        [Required]
        public int? BillingAddressId { get; set; }
        
        [Required]
        public int? ShippingAddressId { get; set; }
        
        [Required]
        public string PaymentMethod { get; set; }
        
        public string Notes { get; set; }
        
        [Required]
        public List<OrderItemCreateDto> Items { get; set; } = new List<OrderItemCreateDto>();
    }

    public class OrderItemCreateDto
    {
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }

    public class OrderUpdateDto
    {
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentTransactionId { get; set; }
        public string Notes { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
    }

    public class OrderStatusUpdateDto
    {
        [Required]
        public string Status { get; set; }
        public string Notes { get; set; }
    }

    public class OrderPaymentUpdateDto
    {
        [Required]
        public string PaymentStatus { get; set; }
        public string PaymentTransactionId { get; set; }
        public string Notes { get; set; }
    }
}
