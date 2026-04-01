using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Numerics;

namespace Domain.Enitites
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        [StringLength(500)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        [StringLength(500)]
        public string Email { get; set; }

        [Required]
        [MaxLength(15)]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string? PersonalPhoto { get; set; }

        public bool? IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int RoleId { get; set; }

        public Role Role { get; set; } // Customer, Vendor, Admin

        public ICollection<Order> Orders { get; set; }

        public ICollection<Cart> Carts { get; set; }

        public ICollection<Address> Addresses { get; set; }

        // Navigation Properties
        //public int VendorId { get; set; }
        //public Vendor Vendor { get; set; }

    }

}
