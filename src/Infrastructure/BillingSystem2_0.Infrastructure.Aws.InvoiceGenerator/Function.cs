using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;
[assembly: LambdaSerializer(typeof(JsonConvert))]

namespace BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator;
public class Function
{
    private readonly IServiceCollection _serviceCollection;
    private readonly IConfiguration _configuration;
    private readonly ISqsMessageHandler _handler;

    public Function()
    {
        _configuration = GetConfiguration();
        _serviceCollection = new ServiceCollection()
            .RegisterLambdaFunction(_configuration);

        _handler = _serviceCollection.BuildServiceProvider().GetService<ISqsMessageHandler>();
    }

    public async Task Handler(SQSEvent sqsEvent, ILambdaContext context)
    {
        try
        {
            foreach (var record in sqsEvent.Records)
            {
                await Handle(record, context);
            }
        }
        catch (Exception ex)
        {
            context.Logger.LogError($"Invoice Pdf creation failed:{ex.Message} ");
        }
        
    }

    private IConfiguration GetConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(Environment.CurrentDirectory)
            .AddJsonFile("appsettings.json", false, true)
            .Build();
    }
    private async Task Handle(SQSMessage message, ILambdaContext context)
    {
        var dto = JsonConvert.DeserializeObject<GenerateInvoiceDto>(message.Body);
        if (dto == null)
        {
            context.Logger.LogInformation($"Invoice processing failed!");
        }
        context.Logger.LogInformation($"Processed invoice with Id: {dto.InvoiceId}");

        var isHandled = await _handler.HandleAsync(message);

        if (isHandled)
        {
            context.Logger.LogInformation($"Invoice Pdf was created for InvoiceId: {dto.InvoiceId}");
        }
        else
        {
            context.Logger.LogInformation($"Invoice Pdf creation failed, invoiceId: {dto.InvoiceId}");
        }
    }
}
