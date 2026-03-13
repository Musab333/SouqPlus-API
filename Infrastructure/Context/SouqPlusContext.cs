using Domain.Enitites;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Infrastructure.Context
{
    public class SouqPlusContext : DbContext
    {
        public SouqPlusContext(DbContextOptions<SouqPlusContext> options)
        : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Stop Cascade Delete Globally
            var relationShip = modelBuilder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys());
            foreach (var relationship in relationShip)
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            base.OnModelCreating(modelBuilder);

            // Seed Data Status Vendor
        //    modelBuilder.Entity<VendorStatus>().HasData(
        //        new VendorStatus { StatusVendorId = 1, StatusVendorName = "Pending", VendorStatusRole = Domain.Enums.VendorStatusRole.Pending },
        //        new VendorStatus { StatusVendorId = 2, StatusVendorName = "Approved", VendorStatusRole = Domain.Enums.VendorStatusRole.Approved },
        //        new VendorStatus { StatusVendorId = 3, StatusVendorName = "Stopped", VendorStatusRole = Domain.Enums.VendorStatusRole.Stopped }
        //        );

        //    modelBuilder.Entity<OrderStatus>().HasData(
        //        new OrderStatus { OrderStatusId = 1, Name = "Pending", orderStatusRole = Domain.Enums.OrderStatusRole.Pending },
        //        new OrderStatus { OrderStatusId = 2, Name = "Processing", orderStatusRole = Domain.Enums.OrderStatusRole.Processing },
        //        new OrderStatus { OrderStatusId = 3, Name = "Shipped", orderStatusRole = Domain.Enums.OrderStatusRole.Shipped },
        //        new OrderStatus { OrderStatusId = 4, Name = "Delivered", orderStatusRole = Domain.Enums.OrderStatusRole.Delivered }
        //        );
        }

        // 
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RefershToken> RefershTokens { get; set; }
        public DbSet<Vendor> Vendors { get; set; }     
        public DbSet<CategoryCommissionRate> CategoryCommissionRates { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Payment> Payments { get; set; }

        //public DbSet<OrderStatus> OrderStatus { get; set; }
        //public DbSet<VendorStatus> StatusVendors { get; set; }
    }
  }
