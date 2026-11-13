namespace BillingSystem2_0.WebApi.Models.Auth
{
    public record LoginRequest
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
    }
}
