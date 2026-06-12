namespace Application.Services.AddressService.DTOs
{
    public class GetAddressResponseTDO
    {
        public int AddressId { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Building { get; set; }
        public int UserId { get; set; }
    }
}
