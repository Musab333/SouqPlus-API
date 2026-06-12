using Application.Services.OrderService;
using Application.Services.OrderService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("Checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestTDO requestTDO)
        {
            var result = await _orderService.Checkout(requestTDO);
            return Ok(result);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("GetMyOrders")]
        public async Task<IActionResult> GetMyOrders([FromBody] GetOrdersRequestTDO requestTDO)
        {
            var result = await _orderService.GetMyOrders(requestTDO);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var result = await _orderService.GetOrderById(id);
            return Ok(result);
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("GetVendorOrderItems")]
        public async Task<IActionResult> GetVendorOrderItems([FromBody] GetVendorOrderItemsRequestTDO requestTDO)
        {
            var result = await _orderService.GetVendorOrderItems(requestTDO);
            return Ok(result);
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("UpdateItemStatus/{orderItemId}")]
        public async Task<IActionResult> UpdateOrderItemStatus(int orderItemId, [FromBody] UpdateOrderItemStatusRequestTDO requestTDO)
        {
            await _orderService.UpdateOrderItemStatus(orderItemId, requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders([FromBody] GetOrdersRequestTDO requestTDO)
        {
            var result = await _orderService.GetAllOrders(requestTDO);
            return Ok(result);
        }
    }
}
