using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ElectricalStoreAPI.DTOs
{
    public class CartDto : BaseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
        public decimal TotalPrice { get; set; }
        public int TotalItems { get; set; }
    }

    public class CartItemDto : BaseDto
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImageUrl { get; set; }
        public string ProductSku { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal? DiscountPrice { get; set; }
        public decimal TotalPrice => (DiscountPrice ?? UnitPrice) * Quantity;
        public bool IsAvailable { get; set; } = true;
        public int AvailableStock { get; set; }
    }

    public class CartItemCreateDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }

    public class CartItemUpdateDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
