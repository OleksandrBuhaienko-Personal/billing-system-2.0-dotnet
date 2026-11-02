using Amazon.SQS;
using Amazon.SQS.Model;
using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Interfaces.Services.Messaging;
using Newtonsoft.Json;

namespace BillingSystem2_0.Infrastructure.Aws.Messaging.Services
{
    public class AwsSqsMessagingService : IMessagingService
    {
        private readonly AmazonSQSClient _client;
        private readonly MailingConfig _config;

        public AwsSqsMessagingService(AmazonSQSClient client, MailingConfig config)
        {
            _client = client;
            _config = config;
        }


        public async Task SendMessageAsync(GenerateInvoiceDto dto)
        {
            try
            {
                var messageBody = JsonConvert.SerializeObject(dto);
                await _client.SendMessageAsync(_config.SqsQueueUrl, messageBody);
            }
            catch (QueueDoesNotExistException ex)
            {
                if (ex.InnerException != null) throw ex.InnerException;
                else throw ex;
            }
            catch (InvalidMessageContentsException ex)
            {
                if (ex.InnerException != null) throw ex.InnerException;
                else throw ex;
            }
            catch (Exception ex) 
            {
                throw new NullReferenceException("The message was not delivered!");
            }
        }

    }
}
