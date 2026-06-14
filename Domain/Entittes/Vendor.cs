using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Enitites
{
    public class Vendor
    {
        public int VendorId { get; set; }
        [Required]
        [MaxLength(100)]
        [StringLength(500)]
        public string StoreName { get; set; }

        [Required]
        [MaxLength(100)]
        [StringLength(500)]
        public string VendorName { get; set; }

        public string Email { get; set; }

        public string? Description { get; set; }

        public string? Logo { get; set; }

        public VendorStatusRole VendorStatusRole { get; set; } // Pending, Approved, Stopped

        public DateTime CreatedAt { get; set; }

        // Navigation
        //public int CategoryCommissionId { get; set; }
        //public CategoryCommissionRate CommissionRate { get; set; } // %5 - %10 - %15

        public int UserId { get; set; }
        public User User { get; set; }
        public ICollection<Product> Products { get; set; }
        public ICollection<CategoryCommissionRate> CategoryCommissionRates { get; set; }
    }

}
