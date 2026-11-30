using Amazon.Lambda.SQSEvents;
using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Handlers;
using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Interfaces;
using BillingSystem2_0.Infrastructure.Aws.Storage.Interfaces;
using Newtonsoft.Json;

namespace BillingSystem2_0.Tests;

// SqsMessageHandler is internal and xUnit only discovers public test classes, so the
// class under test is passed by type and exposed through its (internal) interface.
public sealed class SqsMessageHandlerTests() : UnitTestsBase(typeof(SqsMessageHandler))
{
  private ISqsMessageHandler TestInstance => GetTestInstance<ISqsMessageHandler>();

  private static readonly DateTime CreatedDate = new(2026, 11, 24, 10, 30, 15, DateTimeKind.Utc);

  [Fact]
  public async Task HandleAsync_Returns_False_When_Invoice_Does_Not_Exist()
  {
    // Arrange
    var dto = CreateDto(Guid.NewGuid());

    Dependency<IInvoiceService>()
      .Setup(s => s.GetByIdAsync(dto.InvoiceId))
      .ReturnsAsync((Invoice)null!);

    // Act
    var result = await TestInstance.HandleAsync(CreateMessage(dto));

    // Assert
    result.ShouldBeFalse();

    Dependency<IInvoiceGenerationService>()
      .Verify(s => s.GenerateInvoicePdf(It.IsAny<GenerateInvoiceDto>()), Times.Never);
    Dependency<IStorageService>()
      .Verify(s => s.UploadInvoiceAsync(It.IsAny<byte[]>(), It.IsAny<string>()), Times.Never);
    Dependency<IInvoiceService>()
      .Verify(s => s.UpdateAsync(It.IsAny<Invoice>()), Times.Never);
  }

  [Fact]
  public async Task HandleAsync_Uploads_Pdf_And_Saves_DocumentUrl_When_Invoice_Exists()
  {
    // Arrange
    var invoice = new Invoice(Guid.NewGuid());
    var dto = CreateDto(invoice.Id);
    var pdfBytes = new byte[] { 1, 2, 3 };
    var expectedFileName = $"{invoice.Id}_20261124103015.pdf";
    const string documentUrl = "https://storage.local/invoices/invoice.pdf";

    Dependency<IInvoiceService>()
      .Setup(s => s.GetByIdAsync(invoice.Id))
      .ReturnsAsync(invoice);

    Dependency<IInvoiceGenerationService>()
      .Setup(s => s.GenerateInvoicePdf(It.Is<GenerateInvoiceDto>(d =>
        d.InvoiceId == invoice.Id && d.EmployeeFullName == dto.EmployeeFullName)))
      .Returns(pdfBytes);

    Dependency<IStorageService>()
      .Setup(s => s.UploadInvoiceAsync(pdfBytes, expectedFileName))
      .ReturnsAsync(documentUrl);

    Dependency<IInvoiceService>()
      .Setup(s => s.UpdateAsync(invoice))
      .ReturnsAsync(invoice);

    // Act
    var result = await TestInstance.HandleAsync(CreateMessage(dto));

    // Assert
    result.ShouldBeTrue();
    invoice.DocumentUrl.ShouldBe(documentUrl);

    Dependency<IStorageService>()
      .Verify(s => s.UploadInvoiceAsync(pdfBytes, expectedFileName), Times.Once);
    Dependency<IInvoiceService>()
      .Verify(s => s.UpdateAsync(invoice), Times.Once);
  }

  [Fact]
  public async Task HandleAsync_Does_Not_Update_Invoice_When_Upload_Fails()
  {
    // Arrange
    var invoice = new Invoice(Guid.NewGuid());
    var dto = CreateDto(invoice.Id);

    Dependency<IInvoiceService>()
      .Setup(s => s.GetByIdAsync(invoice.Id))
      .ReturnsAsync(invoice);

    Dependency<IInvoiceGenerationService>()
      .Setup(s => s.GenerateInvoicePdf(It.IsAny<GenerateInvoiceDto>()))
      .Returns(new byte[] { 1 });

    Dependency<IStorageService>()
      .Setup(s => s.UploadInvoiceAsync(It.IsAny<byte[]>(), It.IsAny<string>()))
      .ThrowsAsync(new InvalidOperationException("storage is down"));

    // Act
    var act = () => TestInstance.HandleAsync(CreateMessage(dto));

    // Assert
    var exception = await Should.ThrowAsync<InvalidOperationException>(act);
    exception.Message.ShouldBe("storage is down");
    invoice.DocumentUrl.ShouldBeNull();

    Dependency<IInvoiceService>()
      .Verify(s => s.UpdateAsync(It.IsAny<Invoice>()), Times.Never);
  }

  private static GenerateInvoiceDto CreateDto(Guid invoiceId) => new()
  {
    InvoiceId = invoiceId,
    EmployeeFullName = "Jane Doe",
    CreatedDate = CreatedDate,
    DateFrom = CreatedDate.AddDays(-30),
    DateTo = CreatedDate,
    DepartmentName = "Engineering",
    ProjectName = "Billing",
    EmployeeWorkdaysHours = 160,
    Total = 4000m
  };

  private static SQSEvent.SQSMessage CreateMessage(GenerateInvoiceDto dto) => new()
  {
    MessageId = Guid.NewGuid().ToString(),
    Body = JsonConvert.SerializeObject(dto)
  };
}
