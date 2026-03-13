namespace Application.Services.CurrentUserService
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        int? VendorId { get; }
        int? CustomerId { get; }
        string? Name { get; }
        string? Email { get; }
        string? MobilePhone { get; }
        string? Role { get; }
    }
}
