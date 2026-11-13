namespace BillingSystem2_0.WebApi.Models.Users
{
    public record CreateUserRequest
    {
        public string? Email { get; set; }
        public string? Password{ get; set; }
    }
}
