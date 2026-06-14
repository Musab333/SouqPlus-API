using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.VendorUserService.DTOs;
using Domain.Enitites;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.VendorUserService
{
    public class VendorUserService : IVendorUserService
    {
        private readonly IGenericRrepository<User> _userRepo;
        private readonly IGenericRrepository<Vendor> _vendorRepo;
        private readonly IGenericRrepository<Role> _roleRepo;
        private readonly IGenericRrepository<CategoryCommissionRate> _commissionRateRepo;
        private readonly ICurrentUserService _currentUserService;
        //private readonly IFileService _fileService;
        //private readonly IGenericRrepository<Order> _orderRepo;
        public VendorUserService(IGenericRrepository<User> userRepo, IGenericRrepository<Role> roleRepo, IGenericRrepository<Vendor> vendorRepo, IGenericRrepository<CategoryCommissionRate> commissionRateRepo, ICurrentUserService currentUserService)
        {
            _vendorRepo = vendorRepo;
            _userRepo = userRepo;
            _roleRepo = roleRepo;
            _commissionRateRepo = commissionRateRepo;
            _currentUserService = currentUserService;
            //_fileService = fileService;
            //_orderRepo = orderRepo;
        }

        public async Task VendorRegistration(VendorUserRegistrationRequestTDO requestTDO)
        {
            await RegistrationValidation(requestTDO);

            // Get Vendor Role
            var vendorUserRole = await _roleRepo.GetAll().FirstOrDefaultAsync(x => x.Code == SystemRole.vendor);

            // Create User
            var user = new User 
            {
                Name = requestTDO.VendorName,
                Email = requestTDO.Email,
                Phone = requestTDO.Phone,
                RoleId = vendorUserRole.RoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Hash Password
            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, requestTDO.Password);

            await _userRepo.InsertAsync(user);
            await _userRepo.SaveChangesAsync();

            // Validate CategoryCommissionId exists
            //var commissionRate = await _commissionRateRepo.GetByIdAsync(requestTDO.CategoryCommissionId);
            //if (commissionRate == null)
            //{
            //    throw new Exception($"CategoryCommissionRate with ID {requestTDO.CategoryCommissionId} not found.");
            //}

            // Create Vendor
            var vendorUser = new Vendor
            {   
                UserId = user.UserId,
                VendorName = requestTDO.VendorName,
                Email = requestTDO.Email,
                StoreName = requestTDO.StoreName,
                Description = requestTDO.Description,
                Logo = requestTDO.Logo,
                VendorStatusRole = VendorStatusRole.Pending,
                CreatedAt = DateTime.UtcNow,
                //CategoryCommissionId = requestTDO.CategoryCommissionId
            };
            await _vendorRepo.InsertAsync(vendorUser);
            
            try
            {
                await _vendorRepo.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception($"Database update error: {innerMessage}");
            }
        }

        public async Task<PaginationResponseDTO<GetVendorAccountResponseTDO>> GetAllVendorUsers(GetVendorUsersRequestTDO requestTDO)
        {
            var query = _vendorRepo.GetAll()
                .Include(x => x.User)
                .Include(x => x.Products)
                .AsQueryable();

            // Search by Name or Email
            if (!string.IsNullOrEmpty(requestTDO.SearchTerm))
            {
                // Search in User Name and Email
                query = query.Where(x => x.User.Name.Contains(requestTDO.SearchTerm) || x.User.Email.Contains(requestTDO.SearchTerm));
            }

            // Get Total Count before Pagination
            var count = await query.CountAsync();

            // Apply Pagination
            var result = await query.OrderByDescending(x => x.VendorId)
                .Skip(requestTDO.PageSize * requestTDO.PageIndex)
                .Take(requestTDO.PageSize)
                // Map to Response TDO
                .Select(x => new GetVendorAccountResponseTDO
                {
                    Id = x.VendorId,
                    UserId = x.UserId,
                    vendorName = x.User.Name,
                    Email = x.User.Email,
                    Phone = x.User.Phone,
                    StoreName = x.StoreName,
                    Description = x.Description,
                    Logo = x.Logo,
                    ProductsCount = x.Products.Count,
                }).ToListAsync();

            // Return Paginated Response
            return new PaginationResponseDTO<GetVendorAccountResponseTDO>
            {
                Items = result,
                Count = count
            };
        }

        public async Task<GetVendorAccountResponseTDO> GetVendorUserAccount()
        {
            var userId = _currentUserService.UserId;
            // Get Vendor with User Info
            var vendorUser = await _vendorRepo.GetAll()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.UserId == userId);
            // Validation
            if (vendorUser == null)
            {
                throw new Exception("Vendor user not found");
            }
            // Map to Response TDO
            var response = new GetVendorAccountResponseTDO
            {
                Id = vendorUser.VendorId,
                UserId = vendorUser.UserId,
                vendorName = vendorUser.User.Name,
                Email = vendorUser.User.Email,
                Phone = vendorUser.User.Phone,
                StoreName = vendorUser.StoreName,
                Description = vendorUser.Description,
                Logo = vendorUser.Logo
            };
            return response;
        }

        public async Task UpdateVendorUserAccount(UpdateVendorUserRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;

            await RegistrationValidation(requestTDO, userId);
            // Get User and Customer
            var user = await _userRepo.GetByIdAsync(userId.Value);
            // Get Customer with User Info
            var vendorUser = await _vendorRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId);

            if (user == null)
            {
                throw new Exception("User not found");
                //return null;
            }
            if (vendorUser == null)
            {
                //return null;
                throw new Exception("Vendor user not found");
            }

            // Update User Info
            user.Name = requestTDO.VendorName;
            user.Email = requestTDO.Email;
            user.Phone = requestTDO.Phone;

            // Update Password if provided
            if (requestTDO.DeletePhoto)
            {
                //_fileService.DeleteFile(user.PersonalPhoto);
                //user.PersonalPhoto = null;
            }

            if (requestTDO.PersonalPhoto != null)
            {
                //_fileService.DeleteFile(user.PersonalPhoto);
                //user.PersonalPhoto = await _fileService.SaveFileAsync(requestTDO.PersonalPhoto, "Users");
            }

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            vendorUser.StoreName = requestTDO.VendorName;
            _vendorRepo.Update(vendorUser);
            await _vendorRepo.SaveChangesAsync();
        }

        // Validation Registration
        private async Task RegistrationValidation(VendorUserRegistrationRequestTDO requestTDO, int? id = null)
        {
            if (id == null)
            {
                // Check if Email already exists
                var isEmailExist = await _userRepo.GetAll().AnyAsync(x => x.Email == requestTDO.Email);
                if (isEmailExist)
                {
                    throw new Exception("Email already exists");
                }

                // Check if Phone number already exists
                var isPhoneNumberExist = await _userRepo.GetAll().AnyAsync(x => x.Phone == requestTDO.Phone);
                if (isPhoneNumberExist)
                {
                    throw new Exception("Phone number already exists");
                }
            }
            else
            {
                // When update, check if Email already exists for other users
                var isEmailExist = await _userRepo.GetAll().AnyAsync(x => x.Email == requestTDO.Email && x.UserId != id.Value);
                if (isEmailExist)
                {
                    throw new Exception("Email already exists");
                }
                // When update, check if Phone number already exists for other users
                var isPhoneNumberExist = await _userRepo.GetAll().AnyAsync(x => x.Phone == requestTDO.Phone && x.UserId != id.Value);
                if (isPhoneNumberExist)
                {
                    throw new Exception("Phone number already exists");
                }
            }

        }
        
        public async Task<GetVendorAccountResponseTDO> GetVendorUserById(int id)
        {
            var vendorUser = await _vendorRepo.GetAll()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.VendorId == id);
            
            if (vendorUser == null)
            {
                throw new Exception("Vendor user not found");
            }
            
            var response = new GetVendorAccountResponseTDO
            {
                Id = vendorUser.VendorId,
                UserId = vendorUser.UserId,
                vendorName = vendorUser.User.Name,
                Email = vendorUser.User.Email,
                Phone = vendorUser.User.Phone,
                StoreName = vendorUser.StoreName,
                Description = vendorUser.Description,
                Logo = vendorUser.Logo
            };
            return response;
        }

        public async Task DeleteVendorUser(int id)
        {
            var vendorUser = await _vendorRepo.GetByIdAsync(id);
            if (vendorUser == null)
            {
                throw new Exception("Vendor user not found");
            }

            var user = await _userRepo.GetByIdAsync(vendorUser.UserId);
            
            _vendorRepo.Delete(vendorUser);
            if (user != null)
            {
                _userRepo.Delete(user);
            }
            
            await _vendorRepo.SaveChangesAsync();
            await _userRepo.SaveChangesAsync();
        }
    }
}
