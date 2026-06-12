using Domain.Enums;

namespace Application.Services.OrderService.DTOs
{
    public class UpdateOrderItemStatusRequestTDO
    {
        public OrderStatusRole Status { get; set; }
    }
}
