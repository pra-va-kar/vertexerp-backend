using System.ComponentModel.DataAnnotations;

namespace VertexERP.API.Accounts
{
    public class QueryParamsRequestDto
    {
        public string? FilterQuery { get; set; } = null;
        public string? FilterOn { get; set; } = null;
        
        [Range(1, int.MaxValue, ErrorMessage = "PageSize must be greater than 0.")]
        public int? PageSize { get; set; } = 10;

        [Range(1, int.MaxValue, ErrorMessage = "PageCount must be greater than 0.")]
        public int? PageCount { get; set; } = 1;
    }
}
