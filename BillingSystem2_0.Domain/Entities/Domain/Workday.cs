using BillingSystem2_0.Domain.Entities.BaseEntities;
using Newtonsoft.Json.Linq;
using System;
namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class Workday : BaseEntity
    {
        public static double MaxHours => 24;
        public double Hours { get; set; } = 0;
        public Guid EmployeeId { get; private set; }
        public DateTime Date { get; private set; }
        public virtual Employee Employee { get; private set; }

        public Workday() : base()
        {}
        public Workday(DateTime date, double hours, Guid employeeId) : base()
        {
            ChangeHours(hours);
            ChangeEmployee(employeeId);
            ChangeDate(date);
        }

        public void ChangeHours(double hours)
        {
            if(hours < 0)
            {
                throw new ArgumentException(nameof(hours), $"{ToString()} - Hours cannot be less than zero!");
            }
            if(hours > MaxHours)
            {
                throw new ArgumentException(nameof(hours), $"{ToString()} - Hours cannot be more than maximum hours per day!");
            }
            Hours = hours;
        }

        private void ChangeDate(DateTime date)
        {
            if (date == DateTime.MinValue || date == DateTime.MaxValue)
            {
                throw new ArgumentException(nameof(date), $"{ToString()} - Date is invalid here!");
            }
            Date = DateTime.SpecifyKind(date, DateTimeKind.Utc); 
        }
        private void ChangeEmployee(Guid employeeId)
        {
            if (employeeId == Guid.Empty)
            {
                throw new ArgumentException(nameof(employeeId), $"{ToString()} - The argument is empty!");
            }
            EmployeeId = employeeId;
        }
    }
}
