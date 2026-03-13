namespace Domain.Enitites
{
    public class Cart
    {
        public int CartId { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<CartItem> Items { get; set; }
    }

}
