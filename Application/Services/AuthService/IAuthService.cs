using Application.Services.AuthService.DTOs;

namespace Application.Services.AuthService
{
    public interface IAuthService
    {
        Task<LoginResponseDTO> Login(LoginRequestDTO request);
        Task<string> GenerateNewAccessToken(string refreshToken);
        Task ChangeMyPassword(ChangeMyPasswordRequestDTO request);
        //Task RegisterFirbaseToken(RegisterFirebaseTokenRequest request);
        Task ResetUserPasswordByAdmin(ResetUserPasswordRequestDTO request);
    }
}
