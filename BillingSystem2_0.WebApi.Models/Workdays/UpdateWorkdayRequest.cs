namespace BillingSystem2_0.WebApi.Models.Workdays
{
    public record UpdateWorkdayRequest
    {
        public Guid Id { get; set; }
        public double? Hours { get; set; }
    }
}
