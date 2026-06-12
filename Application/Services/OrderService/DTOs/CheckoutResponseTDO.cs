namespace Application.Services.OrderService.DTOs
{
    public class CheckoutResponseTDO
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public decimal Total { get; set; }
    }
}
