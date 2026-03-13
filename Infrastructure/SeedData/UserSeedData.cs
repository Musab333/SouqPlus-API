using Domain.Enitites;
using Domain.Enums;
using Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.SeedData
{
    public class UserSeedData
    {
        // Seed Data Admin User and Roles
        public static class UserSeedDate
        {
            private readonly static string adminPassword = "Admin@123";
            public static void UserSeed(IServiceProvider serviceProvider)
            {
                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<SouqPlusContext>();
                if (!context.Roles.Any())
                {
                    var roles = new List<Role>
                {
                    new Role { Name = SystemRole.admin.ToString(), Code = SystemRole.admin },
                    new Role { Name = SystemRole.customer.ToString(), Code = SystemRole.customer },
                    new Role { Name = SystemRole.vendor.ToString(), Code = SystemRole.vendor }
                };
                    context.Roles.AddRange(roles);
                    context.SaveChanges();
                }

                if (!context.Users.Any())
                {
                    var adminRoleId = context.Roles.FirstOrDefault(r => r.Code == SystemRole.admin).RoleId;
                    var user = new User
                    {
                        Name = "Admin User",
                        Email = "admin@bsf.com",
                        Phone = "00962795213723",
                        RoleId = adminRoleId
                    };

                    var passwordHasher = new PasswordHasher<User>();
                    user.PasswordHash = passwordHasher.HashPassword(user, adminPassword);

                    context.Users.Add(user);
                    context.SaveChanges();
                }
            }
        }
    }
}
