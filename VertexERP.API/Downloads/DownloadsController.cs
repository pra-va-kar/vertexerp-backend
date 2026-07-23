using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VertexERP.Service.AwsService;

namespace VertexERP.API.Downloads
{
    [SwaggerTag("HR")]
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DownloadsController : ControllerBase
    {
        private readonly IAwsService _awsService;

        public DownloadsController(IAwsService awsService)
        {
            _awsService = awsService;
        }

        [HttpGet("download-file-from-presigned-url")]
        public async Task<IActionResult> DownloadFile(string preSignedUrl)
        {
            var fileName = Path.GetFileName(new Uri(preSignedUrl).AbsolutePath).Split('_').LastOrDefault();
            var data = await _awsService.DownloadFile(preSignedUrl);
            return File(data, "application/octet-stream", fileName);
        }
    }
}
