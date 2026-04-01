using Application.Generic_DTOs;
using Application.Repositories;
using Application.Services.CurrentUserService;
using Application.Services.CustomerUserService.DTOs;
using Domain.Enitites;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.ClientUserService
{
    public class CustomerUserService : ICustomerUserService
    {
        private readonly IGenericRrepository<User> _userRepo;
        private readonly IGenericRrepository<Customer> _customerRepo;
        private readonly IGenericRrepository<Role> _roleRepo;
        private readonly ICurrentUserService _currentUserService;
        //private readonly IFileService _fileService;
        //private readonly IGenericRrepository<Order> _orderRepo;
        public CustomerUserService(IGenericRrepository<User> userRepo, IGenericRrepository<Role> roleRepo, IGenericRrepository<Customer> customerRepo, ICurrentUserService currentUserService)
        {
            _customerRepo = customerRepo;
            _userRepo = userRepo;
            _roleRepo = roleRepo;
            _currentUserService = currentUserService;
            //_fileService = fileService;
            //_orderRepo = orderRepo;
        }

        // Customer Registration 
        public async Task CustomerRegistration(CustomerUserRegistrationRequestTDO requestTDO)
        {
            await RegistrationValidation(requestTDO);

            // Get Customer Role
            var customerUserRole = await _roleRepo.GetAll().FirstOrDefaultAsync(x => x.Code == SystemRole.customer);

            // Create User
            var user = new User
            {
                Name = requestTDO.Name,
                Email = requestTDO.Email,
                Phone = requestTDO.PhonNumber,
                RoleId = customerUserRole.RoleId
            };

            // Hash Password
            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, requestTDO.Password);

            await _userRepo.InsertAsync(user);
            await _userRepo.SaveChangesAsync();

            // Create Customer
            var customerUser = new Customer
            {
                UserId = user.UserId,
                BrithDay = requestTDO.BirthDate
            };
            await _customerRepo.InsertAsync(customerUser);
            await _customerRepo.SaveChangesAsync();
        }

        // Get Customer Info Account
        public async Task<GetCustomerAccountResponseTDO> GetCustomerUserAccount()
        {
            var userId = _currentUserService.UserId;
            // Get Customer with User Info
            var customerUser = await _customerRepo.GetAll()
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.UserId == userId);

            // Validation
            if (customerUser == null)
            {
                throw new Exception("Customer User user not found");
            }
            // Map to Response TDO
            var response = new GetCustomerAccountResponseTDO
            {
                Id = customerUser.CustomerId,
                UserId = customerUser.UserId,
                Name = customerUser.User.Name,
                Email = customerUser.User.Email,
                Phone = customerUser.User.Phone,
                BirthDate = customerUser.BrithDay,
                //PersonalPhoto = customerUser.User.PersonalPhoto,
            };

            return response;
        }

        // Update Customer info Account
        public async Task UpdateCustomerUserAccount(UpdateCustomerUserRequestTDO requestTDO)
        {
            var userId = _currentUserService.UserId;

            await RegistrationValidation(requestTDO, userId);
            // Get User and Customer
            var user = await _userRepo.GetByIdAsync(userId.Value);
            // Get Customer with User Info
            var customerUser = await _customerRepo.GetAll().FirstOrDefaultAsync(x => x.UserId == userId);

            if (user == null)
            {
                //throw new Exception("User not found");
            }
            if (customerUser == null)
            {
                //
                throw new Exception("Customer user not found");
            }

            // Update User Info
            user.Name = requestTDO.Name;
            user.Email = requestTDO.Email;
            user.Phone = requestTDO.PhonNumber;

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

            customerUser.BrithDay = requestTDO.BirthDate;
            _customerRepo.Update(customerUser);
            await _customerRepo.SaveChangesAsync();
        }

        // Get All Customers 
        public async Task<PaginationResponseDTO<GetCustomerAccountResponseTDO>> GetAllCustomerUsers(GetCustomerUsersRequestTDO requestTDO)
        {
            var query = _customerRepo.GetAll()
                .Include(x => x.User)
                //.Include(x => x.Orders)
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
            var result = await query.OrderByDescending(x => x.CustomerId)
                .Skip(requestTDO.PageSize * requestTDO.PageIndex)
                .Take(requestTDO.PageSize)
                // Map to Response TDO
                .Select(x => new GetCustomerAccountResponseTDO
                {
                    Id = x.CustomerId,
                    UserId = x.UserId,
                    Name = x.User.Name,
                    Email = x.User.Email,
                    Phone = x.User.Phone,
                    BirthDate = x.BrithDay,
                    PersonalPhoto = x.User.PersonalPhoto,
                    //OrdersCount = x.Orders.Count()
                }).ToListAsync();
            // Return Paginated Response
            return new PaginationResponseDTO<GetCustomerAccountResponseTDO>
            {
                Items = result,
                Count = count
            };
        }

        // Validation Registration
        private async Task RegistrationValidation(CustomerUserRegistrationRequestTDO request, int? id = null)
        {
            if (id == null)
            {
                // Check if Email already exists
                var isEmailExist = await _userRepo.GetAll().AnyAsync(x => x.Email == request.Email);
                if (isEmailExist)
                {
                    throw new Exception("Email already exists");
                }

                // Check if Phone number already exists
                var isPhoneNumberExist = await _userRepo.GetAll().AnyAsync(x => x.Phone == request.PhonNumber);
                if (isPhoneNumberExist)
                {
                    throw new Exception("Phone number already exists");
                }
            }
            else
            {
                // When update, check if Email already exists for other users
                var isEmailExist = await _userRepo.GetAll().AnyAsync(x => x.Email == request.Email && x.UserId != id.Value);
                if (isEmailExist)
                {
                    throw new Exception("Email already exists");
                }
                // When update, check if Phone number already exists for other users
                var isPhoneNumberExist = await _userRepo.GetAll().AnyAsync(x => x.Phone == request.PhonNumber && x.UserId != id.Value);
                if (isPhoneNumberExist)
                {
                    throw new Exception("Phone number already exists");
                }
            }

        }
    }
}
