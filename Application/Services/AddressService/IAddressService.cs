using Application.Services.AddressService.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.AddressService
{
    public interface IAddressService
    {
        Task AddAddress(AddAddressRequestTDO requestTDO);
        Task UpdateAddress(int id, UpdateAddressRequestTDO requestTDO);
        Task DeleteAddress(int id);
        Task<List<GetAddressResponseTDO>> GetMyAddresses();
        Task<GetAddressResponseTDO> GetAddressById(int id);
    }
}
