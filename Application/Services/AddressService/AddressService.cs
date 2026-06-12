using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.AddressService.DTOs;
using Domain.Enitites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services.AddressService
{
    public class AddressService : IAddressService
    {
        private readonly IGenericRrepository<Address> _addressRepo;
        private readonly ICurrentUserService _currentUserService;

        public AddressService(
            IGenericRrepository<Address> addressRepo,
            ICurrentUserService currentUserService)
        {
            _addressRepo = addressRepo;
            _currentUserService = currentUserService;
        }

        public async Task AddAddress(AddAddressRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized. User not logged in.");
            }

            var address = new Address
            {
                City = requestTDO.City,
                Street = requestTDO.Street,
                Building = requestTDO.Building,
                UserId = userId.Value
            };

            await _addressRepo.InsertAsync(address);
            await _addressRepo.SaveChangesAsync();
        }

        public async Task UpdateAddress(int id, UpdateAddressRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null)
            {
                throw new Exception("Address not found.");
            }

            if (address.UserId != userId.Value)
            {
                throw new Exception("Access denied. You do not own this address.");
            }

            address.City = requestTDO.City;
            address.Street = requestTDO.Street;
            address.Building = requestTDO.Building;

            _addressRepo.Update(address);
            await _addressRepo.SaveChangesAsync();
        }

        public async Task DeleteAddress(int id)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null)
            {
                throw new Exception("Address not found.");
            }

            if (address.UserId != userId.Value)
            {
                throw new Exception("Access denied. You do not own this address.");
            }

            _addressRepo.Delete(address);
            await _addressRepo.SaveChangesAsync();
        }

        public async Task<List<GetAddressResponseTDO>> GetMyAddresses()
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var addresses = await _addressRepo.GetAll()
                .Where(a => a.UserId == userId.Value)
                .ToListAsync();

            return addresses.Select(a => new GetAddressResponseTDO
            {
                AddressId = a.AddressId,
                City = a.City,
                Street = a.Street,
                Building = a.Building,
                UserId = a.UserId
            }).ToList();
        }

        public async Task<GetAddressResponseTDO> GetAddressById(int id)
        {
            var userId = _currentUserService.UserId;
            if (!userId.HasValue)
            {
                throw new Exception("Unauthorized.");
            }

            var address = await _addressRepo.GetByIdAsync(id);
            if (address == null)
            {
                throw new Exception("Address not found.");
            }

            if (address.UserId != userId.Value)
            {
                throw new Exception("Access denied. You do not own this address.");
            }

            return new GetAddressResponseTDO
            {
                AddressId = address.AddressId,
                City = address.City,
                Street = address.Street,
                Building = address.Building,
                UserId = address.UserId
            };
        }
    }
}
