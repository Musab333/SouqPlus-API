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

                // Seed CategoryCommissionRates independently
                if (!context.CategoryCommissionRates.Any())
                {
                    // First ensure a General category exists
                    var generalCategory = context.Categories.FirstOrDefault(c => c.Name == "General");
                    if (generalCategory == null)
                    {
                        generalCategory = new Category
                        {
                            Name = "General",
                            Image = "uploads/categories/general.png",
                            IsActive = true,
                            CategoryCommissionId = 0
                        };
                        context.Categories.Add(generalCategory);
                        context.SaveChanges();
                    }

                    var commissionRate = new CategoryCommissionRate
                    {
                        CategoryId = generalCategory.CategoryId,
                        CategoryName = generalCategory.Name,
                        CommissionRate = 0.10M,
                        CreatedAt = DateTime.UtcNow
                    };
                    context.CategoryCommissionRates.Add(commissionRate);
                    context.SaveChanges();

                    // Update the category to point to the commission rate
                    if (generalCategory.CategoryCommissionId == 0)
                    {
                        generalCategory.CategoryCommissionId = commissionRate.CategoryCommissionId;
                        context.Categories.Update(generalCategory);
                        context.SaveChanges();
                    }
                }
            }
        }
    }
}
