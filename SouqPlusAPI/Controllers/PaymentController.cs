using Application.Services.PaymentService;
using Application.Services.PaymentService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [Authorize]
        [HttpGet("GetByOrderId/{orderId}")]
        public async Task<IActionResult> GetPaymentByOrderId(int orderId)
        {
            var result = await _paymentService.GetPaymentByOrderId(orderId);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("UpdateStatus/{paymentId}")]
        public async Task<IActionResult> UpdatePaymentStatus(int paymentId, [FromBody] UpdatePaymentStatusRequestTDO requestTDO)
        {
            await _paymentService.UpdatePaymentStatus(paymentId, requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAllPayments([FromBody] GetPaymentsRequestTDO requestTDO)
        {
            var result = await _paymentService.GetAllPayments(requestTDO);
            return Ok(result);
        }
    }
}
