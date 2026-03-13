namespace Domain.Enitites
{
    public class Product
    {
        public int ProductId { get; set; }

        public string NameProduct { get; set; }

        //public string Slug { get; set; }

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? SalePrice { get; set; }

        public int StockQuantity { get; set; }

        public string ImageUrl { get; set; }

        public bool? IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public ICollection<ProductImage> Images { get; set; }
    }

}
