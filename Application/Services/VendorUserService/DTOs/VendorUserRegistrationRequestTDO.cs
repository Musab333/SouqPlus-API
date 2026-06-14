using System.ComponentModel.DataAnnotations;

namespace Application.Services.VendorUserService.DTOs
{
    public class VendorUserRegistrationRequestTDO
    {
        //public int VendorId { get; set; }

        public string VendorName { get; set; }

        public string StoreName { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string? Password { get; set; }

        public string? Description { get; set; }

        public string? Logo { get; set; }

        //public int CategoryCommissionId { get; set; }
    }
}
