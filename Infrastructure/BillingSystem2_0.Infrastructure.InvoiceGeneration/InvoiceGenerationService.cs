using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Interfaces.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BillingSystem2_0.Infrastructure.InvoiceGeneration
{
    public class InvoiceGenerationService : IInvoiceGenerationService
    {
        public byte[] GenerateInvoicePdf(GenerateInvoiceDto invoiceDto)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(50);
                    page.Size(PageSizes.A4);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                       .Row(row =>
                       {
                           row.RelativeItem().Column(col =>
                           {
                               col.Item().Text($"Invoice for {invoiceDto.DateFrom.ToString("dd.MM.yyyy")} - {invoiceDto.DateTo.ToString("dd.MM.yyyy")}")
                                   .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);
                           });
                       });

                    page.Content()
                        .PaddingVertical(10)
                        .Column(column =>
                        {
                            column.Spacing(5);

                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Employee: {invoiceDto.EmployeeFullName}");
                                row.ConstantItem(100).AlignRight().Text($"Date: {invoiceDto.CreatedDate:yyyy-MM-dd}");
                            });

                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Department: {invoiceDto.DepartmentName}");
                                row.ConstantItem(150).AlignRight().Text($"Project: {invoiceDto.ProjectName}");
                            });

                            // Spacer
                            column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                            // Invoice Items Table
                            column.Item().Table(table =>
                            {
                                // Total Rows
                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Text($"Total workdays hours: ${invoiceDto.EmployeeWorkdaysHours}").SemiBold();
                                    row.RelativeItem().AlignRight().Text($"Total ${invoiceDto.Total}").SemiBold();
                                });
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text("Thank you for your business!");
                });
            });
            return document.GeneratePdf();
        }
        /// <summary>
        /// Style for table cells
        /// </summary>
        /// <param name="container"></param>
        /// <returns></returns>
        private IContainer CellStyle(IContainer container) 
        {
            return container
                .PaddingVertical(5)
                .PaddingHorizontal(5)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2);
        }
    }
}
