namespace Domain.Enitites
{
    public class ProductImage
    {
        public int ProductImageId { get; set; }

        public string ImageUrl { get; set; }

        public bool? IsPrimary { get; set; }

        // Navigation
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }

}
