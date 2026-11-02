namespace BillingSystem2_0.WebApi.Models.Users
{
    public record UpdateUserRequest
    {
        public Guid Id { get; set; }
        public string? Password { get; set; }

    }
}
