using Application.Generic_DTOs;

namespace Application.Services.VendorUserService.DTOs
{
    public class GetVendorUsersRequestTDO : PaginationRequestDTO
    {
        public string? SearchTerm { get; set; }
    }
}
