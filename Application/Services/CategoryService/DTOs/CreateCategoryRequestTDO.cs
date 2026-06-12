namespace Application.Services.CategoryService.DTOs
{
    public class CreateCategoryRequestTDO
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public bool IsActive { get; set; }
        public int? ParentId { get; set; }
        public decimal CommissionRate { get; set; } = 0.10M; // Default 10%
    }
}
