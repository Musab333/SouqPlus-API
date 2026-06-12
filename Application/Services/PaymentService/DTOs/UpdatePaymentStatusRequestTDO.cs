namespace Application.Services.PaymentService.DTOs
{
    public class UpdatePaymentStatusRequestTDO
    {
        public string Status { get; set; }
        public string? TransactionId { get; set; }
    }
}
