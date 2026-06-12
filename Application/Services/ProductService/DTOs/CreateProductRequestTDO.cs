namespace Application.Services.ProductService.DTOs
{
    public class CreateProductRequestTDO
    {
        public string NameProduct { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string ImageUrl { get; set; }
        public bool? IsActive { get; set; } = true;
    }
}
