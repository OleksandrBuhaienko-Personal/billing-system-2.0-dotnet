using System;

namespace BillingSystem2_0.Domain.Extensions
{
    public static class DateTimeExtensions
    {
        public static int GetWorkingDaysInRange(this DateTime startDate, DateTime endDate)
        {
            int workingDays = 0;
            var currentDate = startDate.Date;

            while (currentDate <= endDate.Date)
            {
                if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    workingDays++;
                }
                currentDate = currentDate.AddDays(1);
            }

            return workingDays;
        }
    }
}