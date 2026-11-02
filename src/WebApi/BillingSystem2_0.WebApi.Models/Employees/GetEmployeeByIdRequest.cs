using Microsoft.AspNetCore.Mvc;

namespace BillingSystem2_0.WebApi.Models.Employees
{
    public record GetEmployeeByIdRequest
    {
        public Guid Id { get; set; }
    }
}
