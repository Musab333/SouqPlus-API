using Application.Generic_DTOs;

namespace Application.Services.ProductService.DTOs
{
    public class GetProductsRequestTDO : PaginationRequestDTO
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public int? VendorId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
