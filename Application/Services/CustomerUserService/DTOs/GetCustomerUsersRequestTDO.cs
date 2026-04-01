using Application.Generic_DTOs;

namespace Application.Services.CustomerUserService.DTOs
{
    public class GetCustomerUsersRequestTDO : PaginationRequestDTO
    {
        public string? SearchTerm { get; set; }
    }
}
