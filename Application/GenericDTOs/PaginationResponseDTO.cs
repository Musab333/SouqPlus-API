namespace Application.Generic_DTOs
{
    public class PaginationResponseDTO<T> where T : class
    {
        public List<T> Items { get; set; }
        public int Count { get; set; }
    }
}
