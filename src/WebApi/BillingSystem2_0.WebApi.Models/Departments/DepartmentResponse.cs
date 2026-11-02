namespace BillingSystem2_0.WebApi.Models.Departments
{
    public record DepartmentResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
