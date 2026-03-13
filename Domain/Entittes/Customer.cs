namespace Domain.Enitites
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public DateTime BrithDay { get; set; }

        // User Enitite 
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
