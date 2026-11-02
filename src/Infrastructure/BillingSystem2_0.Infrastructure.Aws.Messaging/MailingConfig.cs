namespace BillingSystem2_0.Infrastructure.Aws.Messaging
{
    public record MailingConfig
    {
        public string SqsQueueUrl { get; init; } = string.Empty;
        public string AwsAccessKey { get; init; } = string.Empty;
        public string AwsSecretAccessKey { get; init; } = string.Empty;
    }
}
