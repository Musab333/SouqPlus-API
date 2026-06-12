namespace Application.Services.OrderService.DTOs
{
    public class CheckoutRequestTDO
    {
        public int AddressId { get; set; }
        public string PaymentMethod { get; set; }
    }
}
