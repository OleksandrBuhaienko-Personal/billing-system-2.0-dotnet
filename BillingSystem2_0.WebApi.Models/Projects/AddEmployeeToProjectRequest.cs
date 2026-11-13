namespace BillingSystem2_0.WebApi.Models.Projects
{
    public record AddEmployeeToProjectRequest
    {
        public Guid ProjectId { get; set; }
        public Guid EmployeeId { get; set; }
    }
}
