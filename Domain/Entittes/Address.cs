namespace Domain.Enitites
{
    public class Address
    {
        public int AddressId { get; set; }

        public string? City { get; set; }

        public string? Street { get; set; }

        public string? Building { get; set; }

        // Navigation
        public int UserId { get; set; }
        public User User { get; set; }
    }

}
