using System.ComponentModel.DataAnnotations;

namespace ElectricalStoreAPI.DTOs
{
    public class ProductDto : BaseDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public string SKU { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public double? AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Color { get; set; }
        public string Weight { get; set; }
        public string Dimensions { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
    }

    public class ProductCreateDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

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

        [StringLength(255)]
        public string ImageUrl { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [StringLength(100)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Weight { get; set; }

        [StringLength(100)]
        public string Dimensions { get; set; }

        public bool IsFeatured { get; set; } = false;
    }

    public class ProductUpdateDto
    {
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal? Price { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? DiscountPrice { get; set; }

        [StringLength(50)]
        public string SKU { get; set; }

        [StringLength(100)]
        public string Brand { get; set; }

        [StringLength(50)]
        public string Model { get; set; }

        [Range(0, int.MaxValue)]
        public int? StockQuantity { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; }

        public int? CategoryId { get; set; }

        [StringLength(100)]
        public string Color { get; set; }

        [StringLength(50)]
        public string Weight { get; set; }

        [StringLength(100)]
        public string Dimensions { get; set; }

        public bool? IsActive { get; set; }
        public bool? IsFeatured { get; set; }
    }
}
