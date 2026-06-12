using Application.Repositories;
using Application.Services.AuthService.DTOs;
using Application.Services.CurrentUserService;
using Domain.Enitites;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Application.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly ICurrentUserService _currentUserService;
        private readonly IGenericRrepository<User> _userRepository;
        private readonly IGenericRrepository<Vendor> _vendorRepository;
        private readonly IGenericRrepository<Customer> _customerRepository;
        private readonly IGenericRrepository<RefershToken> _refershTokenRepository;
        //private readonly IGenericRepository<FirebaseToken> _firebaseTokenRepository;
        public AuthService(IGenericRrepository<User> userRepository, IGenericRrepository<RefershToken> refershTokenRepository, IConfiguration config, ICurrentUserService currentUserService, IGenericRrepository<Vendor> vendorRepository, IGenericRrepository<Customer> customerRepository)
        {
            _userRepository = userRepository;
            _refershTokenRepository = refershTokenRepository;
            _config = config;
            _currentUserService = currentUserService;
            _vendorRepository = vendorRepository;
            _customerRepository = customerRepository;
            //_firebaseTokenRepository = firebaseTokenRepository;
        }

        public async Task<LoginResponseDTO> Login(LoginRequestDTO requestDTO)
        {
            // Eager loading
            var user = await _userRepository.GetAll()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == requestDTO.Username.Trim().ToLower() || u.Phone == requestDTO.Username.Trim());

            if (user == null)
            {
                return null;
            }
            // Verify password
            var passwordHasher = new PasswordHasher<User>();
            var passwordResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, requestDTO.Password);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return null;
            }
            // Generate refresh token and save to database
            var refershToken = new RefershToken
            {
                UserId = user.UserId,
                Token = GenerateRefreshToken(),
                ExpiryDate = DateTime.UtcNow.AddDays(7)
            };

            await _refershTokenRepository.InsertAsync(refershToken);
            await _refershTokenRepository.SaveChangesAsync();


            var result = new LoginResponseDTO
            {
                Id = user.UserId,
                Name = user.Name,
                Email = user.Email,
                PhonNumber = user.Phone,
                RoleCode = user.Role.Code,
                AccessToken = await GenerateAccessToken(user),
                RefreshToken = refershToken.Token,
            };

            return result;
        }
        // Refresh token to generate new access token
        public async Task<string> GenerateNewAccessToken(string refreshToken)
        {
            var token = await _refershTokenRepository.GetAll()
                .FirstOrDefaultAsync(t => t.Token == refreshToken);

            if (token == null || token.ExpiryDate < DateTime.UtcNow)
            {
                return null;
            }

            var user = await _userRepository.GetAll()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == token.UserId);

            return await GenerateAccessToken(user);
        }

        // Logout by deleting the refresh token from database
        public async Task ChangeMyPassword(ChangeMyPasswordRequestDTO requestDTO)
        {
            var user = await _userRepository.GetByIdAsync(_currentUserService.UserId.Value);

            var passwordHasher = new PasswordHasher<User>();
            var passwordResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, requestDTO.CurrentPassword);

            if (passwordResult == PasswordVerificationResult.Failed)
            {
                throw new Exception("Current password is incorrect.");
            }

            if (requestDTO.NewPassword != requestDTO.ConfirmNewPassword)
            {
                throw new Exception("Confirm password is incorrect.");
            }

            user.PasswordHash = passwordHasher.HashPassword(user, requestDTO.NewPassword);
        }

        // Admin can change any user's password without knowing the current password
        private async Task<string> GenerateAccessToken(User user)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]));

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.MobilePhone, user.Phone),
                new Claim(ClaimTypes.Role, user.Role.Name.ToLower() switch
                {
                    "admin" => "Admin",
                    "vendor" => "Vendor",
                    "customer" => "Customer",
                    _ => user.Role.Name
                }),
            };

            // Add VendorId or CustomerId claim based on the user's role
            var vendorUser = await _vendorRepository.GetAll().FirstOrDefaultAsync(x => x.UserId == user.UserId);
            if (vendorUser != null)
            {
                claims.Add(new Claim("VendorId", vendorUser.VendorId.ToString()));
            }
            else
            {
                // If not a vendor, check if it's a customer
                var customerUser = await _customerRepository.GetAll().FirstOrDefaultAsync(x => x.UserId == user.UserId);
                if (customerUser != null)
                {
                    claims.Add(new Claim("CustomerId", customerUser.CustomerId.ToString()));
                }
            }

            // Generate JWT token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(15),
                Issuer = jwtSection["Issuer"],
                Audience = jwtSection["Audience"],
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            // Create the token
            var handler = new JwtSecurityTokenHandler();
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);

        }

        // Generate a secure random refresh token
        private string GenerateRefreshToken()
        {
            var random = new byte[64];
            RandomNumberGenerator.Fill(random);
            return Convert.ToBase64String(random);
        }

        // RegisterFirbaseToken
        //public async Task RegisterFirbaseToken(RegisterFirebaseTokenRequest request)
        //{
        //    var userId = _currentUserService.UserId.Value;

        //    var existingToken = await _firebaseTokenRepository.GetAll()
        //        .FirstOrDefaultAsync(t => t.Token == request.Token && t.UserId == userId);

        //    if (existingToken == null)
        //    {
        //        var firebaseToken = new FirebaseToken
        //        {
        //            UserId = userId,
        //            Token = request.Token
        //        };
        //        await _firebaseTokenRepository.InsertAsync(firebaseToken);
        //        await _firebaseTokenRepository.SaveChangesAsync();
        //    }
        //}

        public async Task ResetUserPasswordByAdmin(ResetUserPasswordRequestDTO requestDTO)
        {
            var user = await _userRepository.GetByIdAsync(requestDTO.UserId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            var passwordHasher = new PasswordHasher<User>();
            user.PasswordHash = passwordHasher.HashPassword(user, requestDTO.NewPassword);

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();
        }
    }
}
