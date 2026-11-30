using BillingSystem2_0.Domain.Entities.BaseEntities;
using System;

namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class Invoice : BaseEntity
    {
        public Guid EmployeeId { get; private set; }
        /// <summary>Link to the generated PDF. Null until invoice generation has finished.</summary>
        public string? DocumentUrl { get; private set; }
        public int MonthOfCreating { get; private set; }
        public int YearOfCreating { get; private set; }
        public virtual Employee Employee { get; set; }

        public Invoice() : base() 
        {
            MonthOfCreating = CreatedAt.Month;
            YearOfCreating = CreatedAt.Year;
        }
        public Invoice(Guid employeeId) : base()
        {
            ChangeEmployeeId(employeeId);
            ChangeCreatingDate(CreatedAt.Month, CreatedAt.Year);
        }

        public void ChangeDocumentUrl(string documentUrl)
        {
            if (string.IsNullOrEmpty(documentUrl) || string.IsNullOrWhiteSpace(documentUrl))
            {
                throw new ArgumentNullException(nameof(documentUrl), $"{ToString()} - Argument is null or empty here!");
            }
            DocumentUrl = documentUrl;
        }
        private void ChangeCreatingDate(int monthOfCreating, int yearOfCreating)
        {
            if (monthOfCreating < 1 || monthOfCreating > 12 || yearOfCreating < DateTime.Now.Year - (DateTime.Now.Year % 100))
            {
                throw new ArgumentException(nameof(monthOfCreating) + nameof(yearOfCreating),
                    $"{ToString()} - The argument is incorrect here!");
            }
            MonthOfCreating = monthOfCreating;
            YearOfCreating = yearOfCreating;
        }
        private void ChangeEmployeeId(Guid employeeId)
        {
            if (employeeId == null || employeeId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(employeeId), $"{ToString()} - The argument is null here!");
            }
            EmployeeId = employeeId;
        }
    }
}
