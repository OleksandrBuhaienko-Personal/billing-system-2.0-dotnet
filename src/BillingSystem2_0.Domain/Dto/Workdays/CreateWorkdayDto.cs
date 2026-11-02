using System;

namespace BillingSystem2_0.Domain.Dto.Workdays
{
    public class CreateWorkdayDto
    {
        public double Hours { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
    }
}
