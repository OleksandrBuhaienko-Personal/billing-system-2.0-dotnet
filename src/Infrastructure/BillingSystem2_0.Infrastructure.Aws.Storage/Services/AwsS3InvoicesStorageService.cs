using Amazon.S3;
using Amazon.S3.Model;
using BillingSystem2_0.Infrastructure.Aws.Storage.Interfaces;
using Microsoft.Extensions.Options;

namespace BillingSystem2_0.Infrastructure.Aws.Storage.Services
{
    public class AwsS3InvoicesStorageService : IStorageService
    {
        private readonly string baseObjectKey = "invoices/";
        private readonly IAmazonS3 _client;

        private readonly IOptions<StorageConfig> _storageConfig;
        public AwsS3InvoicesStorageService(IAmazonS3 client, IOptions<StorageConfig> storageConfig)
        {
            _client = client;
            _storageConfig = storageConfig;
        }

        public async Task<string> UploadInvoiceAsync(byte[] pdfBytes, string fileName)
        {
            string objectKey = baseObjectKey + fileName;
            using (var memoryStream = new MemoryStream(pdfBytes))
            {
                var putObjectRequest = new PutObjectRequest
                {
                    BucketName = _storageConfig.Value.BucketName, 
                    Key = objectKey,
                    InputStream = memoryStream, 
                    ContentType = "application/pdf",
                    CannedACL = S3CannedACL.PublicRead
                };
                var response = await _client.PutObjectAsync(putObjectRequest);
            }
            return GeneratePublicUrl(fileName, objectKey);
        }
        public async Task<byte[]> GetInvoiceAsync(string fileName)
        {
            string objectKey = baseObjectKey + fileName;
            using (var response = await _client.GetObjectAsync(_storageConfig.Value.BucketName, objectKey))
            {
                using (var memoryStream = new MemoryStream())
                {
                    await response.ResponseStream.CopyToAsync(memoryStream);
                    return memoryStream.ToArray();
                }
            }
        }
        private string GeneratePublicUrl(string fileName, string objectKey)
        {
            string publicUrl = $"https://{_storageConfig.Value.BucketName}.s3.{_storageConfig.Value.Region}.amazonaws.com/{objectKey}";
            return publicUrl;
        }
    }
}
