using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricalStoreAPI.Data.Models
{
    public enum NotificationType
    {
        OrderStatusUpdate,
        PaymentReceived,
        ShipmentUpdate,
        PriceDrop,
        BackInStock,
        System,
        Promotional
    }

    public enum NotificationStatus
    {
        Unread,
        Read,
        Archived
    }

    public class Notification
    {
        [Key]
        public int Id { get; set; }

        // Foreign key
        [Required]
        public int UserId { get; set; }

        // Notification details
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        public string Message { get; set; }

        [Required]
        public NotificationType Type { get; set; }

        [Required]
        public NotificationStatus Status { get; set; } = NotificationStatus.Unread;

        // Optional reference to related entity (e.g., OrderId, ProductId)
        public string ReferenceId { get; set; }

        [StringLength(100)]
        public string ReferenceType { get; set; }

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReadAt { get; set; }
        public DateTime? ExpiresAt { get; set; }

        // Helper method to mark as read
        public void MarkAsRead()
        {
            if (Status == NotificationStatus.Unread)
            {
                Status = NotificationStatus.Read;
                ReadAt = DateTime.UtcNow;
            }
        }
    }
}
