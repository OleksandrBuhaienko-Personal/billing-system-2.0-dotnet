namespace BillingSystem2_0.WebApi.Models.Users
{
    public record UserResponse
    {
        public Guid Id { get; set; }
        public string? Email { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
