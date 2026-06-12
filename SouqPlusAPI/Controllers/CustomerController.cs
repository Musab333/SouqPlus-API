using Application.Services.ClientUserService;
using Application.Services.CustomerUserService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerUserService _customerUserService;
        public CustomerController(ICustomerUserService customerUserService)
        {
            _customerUserService = customerUserService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> RegisterCustomerUser([FromBody] CustomerUserRegistrationRequestTDO requestTDO)
        {
            await _customerUserService.CustomerRegistration(requestTDO);
            return Ok();
        }

        //[Authorize(Roles = "User")]
        [Authorize(Roles = "Customer")]
        [HttpGet("MyAccount")]
        public async Task<IActionResult> GetMyAccount()
        {
            var response = await _customerUserService.GetCustomerUserAccount();
            return Ok(response);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("UpdateMyAccount")]
        public async Task<IActionResult> UpdateCustomerUserAccount([FromForm] UpdateCustomerUserRequestTDO requestTDO)
        {
            await _customerUserService.UpdateCustomerUserAccount(requestTDO);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("GetAllClientUsers")]
        public async Task<IActionResult> GetAllCustomerUsers([FromBody] GetCustomerUsersRequestTDO requestTDO)
        {
            var response = await _customerUserService.GetAllCustomerUsers(requestTDO);
            return Ok(response);
        }
    }
}
