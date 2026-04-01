using Application.Services.AuthService;
using Application.Services.AuthService.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SouqPlusAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthenticationController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO requestDTO)
        {
            var result = await _authService.Login(requestDTO);

            if (result == null)
            {
                return Unauthorized(new { Message = "Invalid username or password." });
            }

            return Ok(result);
        }

        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(string refreshToken)
        {
            var newAccessToken = await _authService.GenerateNewAccessToken(refreshToken);
            if (newAccessToken == null)
            {
                return Unauthorized(new { Message = "Invalid refresh token." });
            }
            return Ok(newAccessToken);
        }

        [HttpPost("ChangeMyPassword")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangeMyPasswordRequestDTO requestDTO)
        {
            await _authService.ChangeMyPassword(requestDTO);
            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("ResetUserPasswordByAdmin")]
        public async Task<IActionResult> ResetUserPasswordByAdmin([FromBody] ResetUserPasswordRequestDTO requestDTO)
        {
            await _authService.ResetUserPasswordByAdmin(requestDTO);
            return Ok();
        }

        //[HttpPost("RegisterFirbaseToken")]
        //public async Task<IActionResult> RegisterFirbaseToken([FromBody] RegisterFirebaseTokenRequestDTO requestDTO)
        //{
        //    await _authService.RegisterFirbaseToken(requestDTO);
        //    return Ok();
        //}

    }
}

