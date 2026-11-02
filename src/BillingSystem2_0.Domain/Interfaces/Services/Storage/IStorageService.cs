using System.Threading.Tasks;

namespace BillingSystem2_0.Infrastructure.Aws.Storage.Interfaces
{
    public interface IStorageService
    {
        Task<string> UploadInvoiceAsync(byte[] pdfBytes, string fileName);
        Task<byte[]> GetInvoiceAsync(string fileName);
    }
}
