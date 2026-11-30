namespace BillingSystem2_0.WebApi.Models.Workdays
{
    public record CreateWorkdayRequest
    {
        public double Hours {  get; set; }
        public Guid EmployeeId { get; set; }
        public DateTime Date { get; set; }
    }
}
