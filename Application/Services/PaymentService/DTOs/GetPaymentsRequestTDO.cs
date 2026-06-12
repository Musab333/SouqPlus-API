using Application.Generic_DTOs;

namespace Application.Services.PaymentService.DTOs
{
    public class GetPaymentsRequestTDO : PaginationRequestDTO
    {
        public string? Status { get; set; }
        public string? SearchTerm { get; set; }
    }
}
