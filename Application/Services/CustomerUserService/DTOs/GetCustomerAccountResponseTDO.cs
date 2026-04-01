namespace Application.Services.CustomerUserService.DTOs
{
    public class GetCustomerAccountResponseTDO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public string? PersonalPhoto { get; set; }
        public int OrdersCount { get; set; }
    }
}
