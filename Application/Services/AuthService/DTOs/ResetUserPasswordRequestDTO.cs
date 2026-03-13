namespace Application.Services.AuthService.DTOs
{
    public class ResetUserPasswordRequestDTO
    {
        public int UserId { get; set; }
        public string NewPassword { get; set; }
    }
}
