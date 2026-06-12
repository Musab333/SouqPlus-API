using Application.Services.AddressService;
using Application.Services.AddressService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddAddress([FromBody] AddAddressRequestTDO requestTDO)
        {
            await _addressService.AddAddress(requestTDO);
            return Ok();
        }

        [HttpPost("Update/{id}")]
        public async Task<IActionResult> UpdateAddress(int id, [FromBody] UpdateAddressRequestTDO requestTDO)
        {
            await _addressService.UpdateAddress(id, requestTDO);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteAddress(int id)
        {
            await _addressService.DeleteAddress(id);
            return Ok();
        }

        [HttpGet("GetMyAddresses")]
        public async Task<IActionResult> GetMyAddresses()
        {
            var result = await _addressService.GetMyAddresses();
            return Ok(result);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetAddressById(int id)
        {
            var result = await _addressService.GetAddressById(id);
            return Ok(result);
        }
    }
}
