using Application.Generic_DTOs;
using Application.Services.VendorUserService.DTOs;

namespace Application.Services.VendorUserService
{
    public interface IVendorUserService
    {
        Task VendorRegistration(VendorUserRegistrationRequestTDO requestTDO);
        Task<GetVendorAccountResponseTDO> GetVendorUserAccount();
        Task UpdateVendorUserAccount(UpdateVendorUserRequestTDO requestTDO);
        Task<PaginationResponseDTO<GetVendorAccountResponseTDO>> GetAllVendorUsers(GetVendorUsersRequestTDO requestTDO);
    }
}
