namespace BillingSystem2_0.Infrastructure.Aws.Storage
{
    public sealed class StorageConfig
    {
        public string BucketName { get; init; } = string.Empty;
        public string Region { get; init; } = string.Empty;
    }
}
