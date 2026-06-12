namespace Application.Services.OrderService.DTOs
{
    public class GetVendorOrderItemResponseTDO
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal PriceSnapshot { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
    }
}
