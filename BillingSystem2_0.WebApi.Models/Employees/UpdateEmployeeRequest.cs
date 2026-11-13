namespace BillingSystem2_0.WebApi.Models.Employees
{
    public record UpdateEmployeeRequest
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public decimal Salary { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid ProjectId { get; set; }
    }
}
