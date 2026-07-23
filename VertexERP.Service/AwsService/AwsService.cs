using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Amazon.S3.Util;
using Amazon.S3;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Net;
using Microsoft.AspNetCore.Http.Internal;

namespace VertexERP.Service.AwsService
{
    public class AwsService : IAwsService
    {
        private readonly AwsConfiguration _awsConfiguration;
        private readonly AmazonS3Client _amazonS3Client;
        public AwsService(IOptions<AwsConfiguration> awsConfiguration)
        {
            _awsConfiguration = awsConfiguration.Value;
            _amazonS3Client = new AmazonS3Client(this._awsConfiguration.AwsAccessKeyId, this._awsConfiguration.AwsSecretAccessKey, Amazon.RegionEndpoint.APSoutheast1); ;
        }
        public async Task<string> GetDocumentUrl(string s3DocumentPath)
        {
            var urlRequest = new GetPreSignedUrlRequest()
            {
                BucketName = _awsConfiguration.VertexERPBucket,
                Key = s3DocumentPath,
                Expires = DateTime.UtcNow.AddMinutes(30)
            };

            var url = await Task.Run(() => _amazonS3Client.GetPreSignedURL(urlRequest));
            return url;
        }
        public async Task<AwsResponse> UploadFileAsync(IFormFile file, string s3BucketFilePath)
        {
            try
            {
                if (file == null || file.Length <= 0)
                    return new AwsResponse { Message = "The file is empty", Status = HttpStatusCode.BadRequest };

                var bucketExists = await AmazonS3Util.DoesS3BucketExistV2Async(_amazonS3Client, _awsConfiguration.VertexERPBucket);

                if (!bucketExists) throw new Exception($"Bucket {_awsConfiguration.VertexERPBucket} does not exist.");

                using (var newMemoryStream = new MemoryStream())
                {
                    file.CopyTo(newMemoryStream);

                    var uploadRequest = new TransferUtilityUploadRequest
                    {
                        InputStream = newMemoryStream,
                        Key = s3BucketFilePath,
                        BucketName = _awsConfiguration.VertexERPBucket,
                        ContentType = file.ContentType
                    };

                    var transferUtility = new TransferUtility(_amazonS3Client);

                    await transferUtility.UploadAsync(uploadRequest);
                }

                return new AwsResponse { Message = "The file has been uploaded Successfully", Status = HttpStatusCode.OK };
            }
            catch (AmazonS3Exception e)
            {
                return new AwsResponse { Message = e.Message, Status = e.StatusCode };
            }
            catch (Exception e)
            {
                return new AwsResponse { Message = e.Message, Status = HttpStatusCode.InternalServerError };
            }
        }

        public async Task<AwsResponse> DeleteFileAsync(string s3BucketFileKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(s3BucketFileKey))
                {
                    return new AwsResponse() { Message = "Key is Empty", Status = HttpStatusCode.BadRequest };
                }

                var request = new GetObjectRequest() { BucketName = _awsConfiguration.VertexERPBucket, Key = s3BucketFileKey };
                var response = _amazonS3Client.GetObjectAsync(request);

                if (response == null)
                {
                    return new AwsResponse() { Message = "The file does not found in bucket", Status = HttpStatusCode.NotFound };
                }

                DeleteObjectRequest deleteRequest = new DeleteObjectRequest
                {
                    BucketName = _awsConfiguration.VertexERPBucket,
                    Key = s3BucketFileKey
                };

                await _amazonS3Client.DeleteObjectAsync(deleteRequest);
                return new AwsResponse { Message = "The file was successfully deleted", Status = HttpStatusCode.OK };
            }
            catch (AmazonS3Exception e)
            {
                return new AwsResponse { Message = e.Message, Status = e.StatusCode };
            }
            catch (Exception e)
            {
                return new AwsResponse { Message = e.Message, Status = HttpStatusCode.InternalServerError };
            }
        }
        public async Task<FormFile> DownloadFileFromS3(string filePath)
        {
            try
            {
                var bucketName = _awsConfiguration.VertexERPBucket;

                var getObjectRequest = new GetObjectRequest
                {
                    BucketName = bucketName,
                    Key = filePath 
                };

                using (var response = await _amazonS3Client.GetObjectAsync(getObjectRequest))
                {
                    if (response.HttpStatusCode == HttpStatusCode.OK)
                    {
                        var memoryStream = new MemoryStream();
                        await response.ResponseStream.CopyToAsync(memoryStream);
                        memoryStream.Position = 0;

                        var fileName = Path.GetFileName(filePath);

                        return new FormFile(memoryStream, 0, memoryStream.Length, null, fileName);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (AmazonS3Exception e)
            {
                Console.WriteLine($"Error downloading file from S3: {e.Message}");
                return null;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error downloading file from S3: {e.Message}");
                return null;
            }
        }
        public async Task<byte[]> DownloadFile(string preSignedUrl)
        {
            using (var httpClient = new HttpClient())
            {
                HttpResponseMessage response = await httpClient.GetAsync(preSignedUrl);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsByteArrayAsync();
            }
        }
    }
}
