namespace BillingSystem2_0.WebApi.Models.Departments
{
    public record UpdateDepartmentRequest
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }
}
