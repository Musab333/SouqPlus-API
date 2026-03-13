namespace Domain.Enitites
{
    public class Order
    {
        public int OrderId { get; set; }

        public string OrderNumber { get; set; }

        public decimal Subtotal { get; set; }

        public decimal ShippingFee { get; set; }

        public decimal Discount { get; set; }

        public decimal Total { get; set; }

        public string PaymentStatus { get; set; }

        public string OrderStatus { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public int UserId { get; set; }
        public User User { get; set; }

        public ICollection<OrderItem> Items { get; set; }
    }

}
