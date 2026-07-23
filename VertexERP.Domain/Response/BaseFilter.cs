namespace VertexERP.Domain.Response
{
    public class BaseFilter
    {
        public int PageNumber { get; set; } = 1; // Current page number
        public int PageSize { get; set; } = 10; // Number of items per page
        public string? SearchTerm { get; set; } // Search term
    }
}
