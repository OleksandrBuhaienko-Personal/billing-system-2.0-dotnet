namespace BillingSystem2_0.WebApi.Models.Departments
{
    public record AddEmployeeToDepartmentRequest
    {
        public Guid DepartmentId { get; set; }
        public Guid EmployeeId { get; set; }
    }
}
