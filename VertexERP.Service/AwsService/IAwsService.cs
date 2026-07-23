using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Internal;

namespace VertexERP.Service.AwsService
{
    public interface IAwsService
    {
        Task<string> GetDocumentUrl(string s3DocumentPath);
        Task<AwsResponse> UploadFileAsync(IFormFile file, string s3BucketFilePath);
        Task<AwsResponse> DeleteFileAsync(string s3BucketFileKey);
        Task<byte[]> DownloadFile(string preSignedUrl);
    }
}
