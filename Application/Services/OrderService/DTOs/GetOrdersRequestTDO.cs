using Application.Generic_DTOs;

namespace Application.Services.OrderService.DTOs
{
    public class GetOrdersRequestTDO : PaginationRequestDTO
    {
        public string? OrderStatus { get; set; }
        public string? SearchTerm { get; set; }
    }
}
