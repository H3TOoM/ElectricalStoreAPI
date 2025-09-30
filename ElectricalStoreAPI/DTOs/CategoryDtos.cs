using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ElectricalStoreAPI.DTOs
{
    public class CategoryDto : BaseDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public int? ParentCategoryId { get; set; }
        public string ParentCategoryName { get; set; }
        public bool IsActive { get; set; }
        public List<CategoryDto> SubCategories { get; set; } = new List<CategoryDto>();
    }

    public class CategoryCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; }

        public int? ParentCategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CategoryUpdateDto
    {
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(255)]
        public string ImageUrl { get; set; }

        public int? ParentCategoryId { get; set; }
        public bool? IsActive { get; set; }
    }

    public class CategoryTreeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public List<CategoryTreeDto> Children { get; set; } = new List<CategoryTreeDto>();
    }
}
