using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Domain.Enitites
{
    public class CategoryCommissionRate
    {
        [Key]
        public int CategoryCommissionId { get; set; }
        public string CategoryName { get; set; }
        public decimal CommissionRate {  get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
