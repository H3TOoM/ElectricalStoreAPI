using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElectricalStoreAPI.Data.Models
{
    public enum AddressType
    {
        Billing,
        Shipping,
        Both
    }

    public class Address
    {
        [Key]
        public int Id { get; set; }

        // Foreign key
        [Required]
        public int UserId { get; set; }

        // Address details
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(100)]
        public string LastName { get; set; }

        [Required]
        [StringLength(100)]
        public string StreetAddress1 { get; set; }

        [StringLength(100)]
        public string StreetAddress2 { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string StateProvince { get; set; }

        [Required]
        [StringLength(20)]
        public string PostalCode { get; set; }

        [Required]
        [StringLength(100)]
        public string Country { get; set; }

        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        public bool IsDefault { get; set; } = false;

        [Required]
        public AddressType AddressType { get; set; } = AddressType.Shipping;

        // Navigation property
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        // Helper method to get full address
        [NotMapped]
        public string FullAddress
        {
            get
            {
                var address = $"{StreetAddress1}";
                if (!string.IsNullOrEmpty(StreetAddress2))
                    address += $", {StreetAddress2}";
                address += $", {City}";
                if (!string.IsNullOrEmpty(StateProvince))
                    address += $", {StateProvince}";
                address += $", {PostalCode}, {Country}";
                return address;
            }
        }

        // Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
