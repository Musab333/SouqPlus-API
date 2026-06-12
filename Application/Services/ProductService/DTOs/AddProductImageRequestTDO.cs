namespace Application.Services.ProductService.DTOs
{
    public class AddProductImageRequestTDO
    {
        public string ImageUrl { get; set; }
        public bool? IsPrimary { get; set; } = false;
    }
}
