using Application.Services.CartService.DTOs;
using System.Threading.Tasks;

namespace Application.Services.CartService
{
    public interface ICartService
    {
        Task<GetCartResponseTDO> GetMyCart();
        Task AddToCart(AddToCartRequestTDO requestTDO);
        Task UpdateCartItem(int cartItemId, UpdateCartItemRequestTDO requestTDO);
        Task RemoveCartItem(int cartItemId);
        Task ClearCart();
    }
}
