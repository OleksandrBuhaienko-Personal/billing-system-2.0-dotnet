using Ts.Finance.UnitTests;

public sealed class UpdateCustomerInvoiceIsActiveStatusHandlerTests
  : UnitTestsBase<UpdateCustomerInvoiceIsActiveStatusHandler>
{
  [Fact]
  public async Task ExecuteAsync_Returns_NotFound_When_Invoice_Does_Not_Exist()
  {
    // Arrange
    var command = new UpdateCustomerInvoiceIsActiveStatusCommand(
      Guid.NewGuid(), true);

    Dependency<IRepository<CustomerInvoice>>()
      .Setup(r => r.FirstOrDefaultAsync(
        It.IsAny<CustomerInvoiceByIdSpec>(),
        It.IsAny<CancellationToken>()))
      .ReturnsAsync((CustomerInvoice?)null);

    // Act
    var result = await TestInstance.ExecuteAsync(command, CancellationToken.None);

    // Assert
    result.Status.ShouldBe(ResultStatus.NotFound);
  }

  [Fact]
  public async Task ExecuteAsync_Updates_IsActive_When_Invoice_Exists()
  {
    // Arrange
    var id = Guid.NewGuid();
    var invoice = new CustomerInvoice(
      id,
      "INV-1",
      DateTime.UtcNow,
      DateTime.UtcNow,
      DateTime.UtcNow)
    {
      IsActive = false
    };

    var command = new UpdateCustomerInvoiceIsActiveStatusCommand(id, true);

    Dependency<IRepository<CustomerInvoice>>()
      .Setup(r => r.FirstOrDefaultAsync(
        It.IsAny<CustomerInvoiceByIdSpec>(),
        It.IsAny<CancellationToken>()))
      .ReturnsAsync(invoice);

    Dependency<IRepository<CustomerInvoice>>()
      .Setup(r => r.UpdateAsync(invoice, It.IsAny<CancellationToken>()))
      .Returns(Task.CompletedTask);

    // Act
    var result = await TestInstance.ExecuteAsync(command, CancellationToken.None);

    // Assert
    result.IsSuccess.ShouldBeTrue();
    result.Value.ShouldBeTrue();
    invoice.IsActive.ShouldBeTrue();

    Dependency<IRepository<CustomerInvoice>>()
      .Verify(r => r.UpdateAsync(invoice, It.IsAny<CancellationToken>()),
        Times.Once);
  }
}
