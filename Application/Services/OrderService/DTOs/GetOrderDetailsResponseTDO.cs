using System.Collections.Generic;

namespace Application.Services.OrderService.DTOs
{
    public class GetOrderDetailsResponseTDO : GetOrderResponseTDO
    {
        public List<GetOrderItemResponseTDO> Items { get; set; } = new List<GetOrderItemResponseTDO>();
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Building { get; set; }
    }
}
