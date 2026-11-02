using BillingSystem2_0.WebApi.Models.Departments;
using BillingSystem2_0.WebApi.Models.Projects;

namespace BillingSystem2_0.WebApi.Models.Employees
{
    public record EmployeeResponse
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public decimal Salary { get; set; }
        public Guid DepartmentId { get; set; }
        public DepartmentResponse Department { get; set; }
        public Guid ProjectId { get; set; }
        public ProjectResponse Project { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
