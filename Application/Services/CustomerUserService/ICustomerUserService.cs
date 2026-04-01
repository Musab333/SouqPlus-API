using Application.Generic_DTOs;
using Application.Services.CustomerUserService.DTOs;

namespace Application.Services.ClientUserService
{
    public interface ICustomerUserService
    {
        Task CustomerRegistration(CustomerUserRegistrationRequestTDO requestTDO);
        Task<GetCustomerAccountResponseTDO> GetCustomerUserAccount();
        Task UpdateCustomerUserAccount(UpdateCustomerUserRequestTDO requestTDO);
        Task<PaginationResponseDTO<GetCustomerAccountResponseTDO>> GetAllCustomerUsers(GetCustomerUsersRequestTDO requestTDO);
    }
}