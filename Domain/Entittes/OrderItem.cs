using Domain.Enums;

namespace Domain.Enitites
{
    public class OrderItem
    { 
        public int OrderItemId { get; set; }

        public int Quantity { get; set; }

        public decimal PriceSnapshot { get; set; }

        public decimal Total { get; set; }

        public OrderStatusRole orderStatusRole { get; set; } // Pending, Processing, Shipped, Delivered

        // Navigation
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }
    }

}
