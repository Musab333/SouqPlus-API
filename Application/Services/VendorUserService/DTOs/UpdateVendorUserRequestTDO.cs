using Microsoft.AspNetCore.Http;

namespace Application.Services.VendorUserService.DTOs
{
    public class UpdateVendorUserRequestTDO : VendorUserRegistrationRequestTDO
    {
        public IFormFile? PersonalPhoto { get; set; }
        public bool DeletePhoto { get; set; }
        public bool IsAvailable { get; set; }
    }
}
