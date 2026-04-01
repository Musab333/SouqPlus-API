using Application.Services.VendorUserService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SouqPlusAPI.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorUserService _vendorUserService;
        public VendorController(IVendorUserService vendorUserService)
        {
            _vendorUserService = vendorUserService;
        }
        
        [HttpPost("Register")]
        public async Task<IActionResult> RegisterVendorUser([FromBody] Application.Services.VendorUserService.DTOs.VendorUserRegistrationRequestTDO requestTDO)
        {
            await _vendorUserService.VendorRegistration(requestTDO);
            return Ok();
        }

        [HttpGet("GetMyAccount")]
        public async Task<IActionResult> GetMyAccount()
        {
            var response = await _vendorUserService.GetVendorUserAccount();
            return Ok(response);
        }

        [Authorize(Roles = "Vendor")]
        [HttpPost("UpdateMyAccount")]
        public async Task<IActionResult> UpdateVendorUserAccount([FromForm] Application.Services.VendorUserService.DTOs.UpdateVendorUserRequestTDO requestTDO)
        {
            await _vendorUserService.UpdateVendorUserAccount(requestTDO);
            return Ok();
        }

        [HttpPost("GetAllVendorUsers")]
        public async Task<IActionResult> GetAllVendorUsers([FromBody] Application.Services.VendorUserService.DTOs.GetVendorUsersRequestTDO requestTDO)
        {
            var response = await _vendorUserService.GetAllVendorUsers(requestTDO);
            return Ok(response);
        }

        //[HttpGet("GetVendorUserById/{id}")]
        //public async Task<IActionResult> GetVendorUserById(int id)
        //{
        //    var response = await _vendorUserService.GetVendorUserById(id);
        //    return Ok(response);
        //}

        //[HttpDelete("DeleteVendorUser/{id}")]
        //public async Task<IActionResult> DeleteVendorUser(int id)
        //{
        //    await _vendorUserService.DeleteVendorUser(id);
        //    return Ok();
        //}

        //[HttpPost("ChangeVendorUserPassword")]
        //public async Task<IActionResult> ChangeVendorUserPassword([FromBody] Application.Services.VendorUserService.DTOs.ChangeVendorUserPasswordRequestTDO requestTDO)
        //{
        //    await _vendorUserService.ChangeVendorUserPassword(requestTDO);
        //    return Ok();
        //}

    }
}
