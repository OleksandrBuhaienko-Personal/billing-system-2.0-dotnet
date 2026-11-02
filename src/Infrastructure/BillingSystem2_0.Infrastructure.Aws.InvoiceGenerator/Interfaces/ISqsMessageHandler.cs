using Amazon.Lambda.SQSEvents;

namespace BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Interfaces
{
    internal interface ISqsMessageHandler
    {
        Task<bool> HandleAsync(SQSEvent.SQSMessage message);
    }
}