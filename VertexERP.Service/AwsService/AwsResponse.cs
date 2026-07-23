using System.Net;
namespace VertexERP.Service.AwsService
{
    public class AwsResponse
    {
        public HttpStatusCode Status { get; set; }
        public string Message { get; set; }
    }
}
