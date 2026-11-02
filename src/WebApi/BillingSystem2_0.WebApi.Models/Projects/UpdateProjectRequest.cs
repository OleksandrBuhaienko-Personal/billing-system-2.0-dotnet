namespace BillingSystem2_0.WebApi.Models.Projects
{
    public record UpdateProjectRequest
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }
}
