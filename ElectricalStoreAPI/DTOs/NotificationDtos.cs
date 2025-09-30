using System;
using System.ComponentModel.DataAnnotations;

namespace ElectricalStoreAPI.DTOs
{
    public class NotificationDto : BaseDto
    {
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string ReferenceId { get; set; }
        public string ReferenceType { get; set; }
        public DateTime? ReadAt { get; set; }
        public bool IsRead => ReadAt.HasValue;
        public DateTime? ExpiresAt { get; set; }
        public bool IsExpired => ExpiresAt.HasValue && ExpiresAt <= DateTime.UtcNow;
    }

    public class NotificationCreateDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Message { get; set; }

        [Required]
        public string Type { get; set; }

        public string ReferenceId { get; set; }
        public string ReferenceType { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }

    public class NotificationUpdateDto
    {
        [StringLength(200)]
        public string Title { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public string ReferenceId { get; set; }
        public string ReferenceType { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public bool? MarkAsRead { get; set; }
    }

    public class NotificationFilterDto : PaginationParams
    {
        public int? UserId { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public bool? IsRead { get; set; }
        public bool? IsExpired { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
