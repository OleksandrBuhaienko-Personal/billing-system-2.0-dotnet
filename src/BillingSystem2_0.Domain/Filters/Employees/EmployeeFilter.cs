using BillingSystem2_0.Domain.Filters.Base;
using System;
namespace BillingSystem2_0.Domain.Filters.Employees
{
    public class EmployeeFilter : BaseFilter
    {
        public Guid? DepartmentId { get; set; } = null;
        public Guid? ProjectId { get; set; } = null;
        
        public decimal Salary { get; set; } = 0;
    }
}
