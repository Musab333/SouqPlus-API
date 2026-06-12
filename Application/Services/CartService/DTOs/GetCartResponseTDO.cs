using System.Collections.Generic;

namespace Application.Services.CartService.DTOs
{
    public class GetCartResponseTDO
    {
        public int CartId { get; set; }
        public List<GetCartItemResponseTDO> Items { get; set; } = new List<GetCartItemResponseTDO>();
        public decimal TotalPrice { get; set; }
    }
}
