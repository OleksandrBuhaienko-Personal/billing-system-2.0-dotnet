using System;

namespace BillingSystem2_0.Domain.Dto.Employees
{
    public class CreateEmployeeDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Salary { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid ProjectId { get; set; }
    }
}
