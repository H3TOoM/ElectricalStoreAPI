namespace ElectricalStoreAPI.Data.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } 
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } 
        public string Role { get; set; } 
        public List<Order>? Orders { get; set; } 
        public List<CartItem>? CartItems { get; set; } 
        public List<Notification>? Notifications { get; set; }
        public List<Address>? Addresses { get; set; } 
    }
}
