using System.Collections.Generic;

namespace Application.Services.CategoryService.DTOs
{
    public class GetCategoryResponseTDO
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public bool IsActive { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        public int ProductsCount { get; set; }
        public decimal CommissionRate { get; set; }
        public List<GetCategoryResponseTDO> Children { get; set; } = new List<GetCategoryResponseTDO>();
    }
}
