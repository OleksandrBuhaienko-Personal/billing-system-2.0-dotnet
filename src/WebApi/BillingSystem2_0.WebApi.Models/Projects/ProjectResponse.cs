namespace BillingSystem2_0.WebApi.Models.Projects
{
    public record ProjectResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
