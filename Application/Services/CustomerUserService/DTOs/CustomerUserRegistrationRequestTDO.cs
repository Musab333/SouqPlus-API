namespace Application.Services.CustomerUserService.DTOs
{
    public class CustomerUserRegistrationRequestTDO
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhonNumber { get; set; }
        public string? Password { get; set; }
        //public string? PersonalPhoto { get; set; }
        public DateTime BirthDate { get; set; }
    }
}
