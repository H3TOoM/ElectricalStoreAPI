using System.ComponentModel.DataAnnotations;

namespace ElectricalStoreAPI.DTOs
{
    public class AddressDto : BaseDto
    {
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string StreetAddress1 { get; set; }
        public string StreetAddress2 { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string PostalCode { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsDefault { get; set; }
        public string AddressType { get; set; }
        public string FullAddress { get; set; }
    }

    public class AddressCreateDto
    {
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

        public bool IsDefault { get; set; } = false;
        public string AddressType { get; set; } = "Shipping";
    }

    public class AddressUpdateDto
    {
        [StringLength(100)]
        public string FirstName { get; set; }

        [StringLength(100)]
        public string LastName { get; set; }

        [StringLength(100)]
        public string StreetAddress1 { get; set; }

        [StringLength(100)]
        public string StreetAddress2 { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string StateProvince { get; set; }

        [StringLength(20)]
        public string PostalCode { get; set; }

        [StringLength(100)]
        public string Country { get; set; }

        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        public bool? IsDefault { get; set; }
        public string AddressType { get; set; }
    }
}
