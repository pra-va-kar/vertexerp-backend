using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using VertexERP.Common.Extension;

namespace VertexERP.Service.Policy
{
    public class PolicyDTO
    {
        [Required]
        public string Name {  get; set; }
        [PdfValidation]
        [Required]
        public IFormFile Document { get; set; }
    }
    public class PolicyResponse
    {
        public string Name { get; set; }
        public string DocumentName { get; set; }
        public string DocumentUrl { get; set; }
        public DateOnly? UpdatedOn { get; set; }
    }
}
