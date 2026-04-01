namespace Application.Generic_DTOs
{
    public class PaginationRequestDTO
    {
        public int PageSize { get; set; } = 10;
        public int PageIndex { get; set; } = 0;
    }
}
