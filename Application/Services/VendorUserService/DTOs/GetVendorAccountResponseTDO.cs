namespace Application.Services.VendorUserService.DTOs
{
    public class GetVendorAccountResponseTDO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string vendorName { get; set; }
        public string StoreName { get; set; }
        public string Logo { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Description { get; set; }
        public DateTime BirthDate { get; set; }
        public int ProductsCount { get; set; } 
    }
}
