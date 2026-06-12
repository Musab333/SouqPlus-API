using Application.Generic_DTOs;
using Domain.Enums;

namespace Application.Services.OrderService.DTOs
{
    public class GetVendorOrderItemsRequestTDO : PaginationRequestDTO
    {
        public OrderStatusRole? OrderStatusRole { get; set; }
    }
}
