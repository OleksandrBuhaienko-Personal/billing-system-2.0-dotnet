namespace BillingSystem2_0.WebApi.Models.Workdays
{
    public record WorkdayResponse
    {
        public Guid Id { get; set; }
        public double Hours { get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date {  get; set; }
    }
}
