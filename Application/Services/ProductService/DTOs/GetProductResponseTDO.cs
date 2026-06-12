using System;
using System.Collections.Generic;

namespace Application.Services.ProductService.DTOs
{
    public class GetProductResponseTDO
    {
        public int ProductId { get; set; }
        public string NameProduct { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? SalePrice { get; set; }
        public int StockQuantity { get; set; }
        public string ImageUrl { get; set; }
        public bool? IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int VendorId { get; set; }
        public string VendorName { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<ProductImageResponseTDO> Images { get; set; } = new List<ProductImageResponseTDO>();
    }
}
