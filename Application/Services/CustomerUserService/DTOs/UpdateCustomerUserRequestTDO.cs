using Microsoft.AspNetCore.Http;

namespace Application.Services.CustomerUserService.DTOs
{
    public class UpdateCustomerUserRequestTDO : CustomerUserRegistrationRequestTDO
    {
        public IFormFile? PersonalPhoto { get; set; }
        public bool DeletePhoto { get; set; }
    }
}
