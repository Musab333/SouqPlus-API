using Application.Services.CartService;
using Application.Services.CartService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("GetMyCart")]
        public async Task<IActionResult> GetMyCart()
        {
            var result = await _cartService.GetMyCart();
            return Ok(result);
        }

        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequestTDO requestTDO)
        {
            await _cartService.AddToCart(requestTDO);
            return Ok();
        }

        [HttpPost("UpdateItem/{cartItemId}")]
        public async Task<IActionResult> UpdateCartItem(int cartItemId, [FromBody] UpdateCartItemRequestTDO requestTDO)
        {
            await _cartService.UpdateCartItem(cartItemId, requestTDO);
            return Ok();
        }

        [HttpDelete("RemoveItem/{cartItemId}")]
        public async Task<IActionResult> RemoveCartItem(int cartItemId)
        {
            await _cartService.RemoveCartItem(cartItemId);
            return Ok();
        }

        [HttpDelete("Clear")]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCart();
            return Ok();
        }
    }
}
