namespace Application.Services.ProductService.DTOs
{
    public class ProductImageResponseTDO
    {
        public int ProductImageId { get; set; }
        public string ImageUrl { get; set; }
        public bool? IsPrimary { get; set; }
    }
}
