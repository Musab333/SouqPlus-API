namespace Application.Services.CartService.DTOs
{
    public class GetCartItemResponseTDO
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal PriceSnapshot { get; set; }
        public decimal ItemTotal { get; set; }
    }
}
