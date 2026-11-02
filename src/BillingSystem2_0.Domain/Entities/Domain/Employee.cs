using BillingSystem2_0.Domain.Entities.BaseEntities;
using BillingSystem2_0.Domain.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class Employee : BaseEntity
    {
        private List<Workday> _workdays;
        private List<Invoice> _invoices;
        private const double normalWorkdayHours = 8;
        private const decimal overtimeMultiplier = 1.3m;

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public decimal Salary { get; private set; }
        public Guid DepartmentId { get; private set; }
        public virtual Department Department { get; set; }
        public Guid ProjectId { get; private set; }
        public virtual Project Project { get; set; }
        public virtual IReadOnlyCollection<Workday> Workdays
        {
            get => new ReadOnlyCollection<Workday>(_workdays);
        }
        public virtual IReadOnlyCollection<Invoice> Invoices
        {
            get => new ReadOnlyCollection<Invoice>(_invoices);
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), $"{ToString()} - The value is null!");
                }
                _invoices = value.ToList();
            }
        }

        public Employee(): base() 
        {
            _invoices = new List<Invoice>();
            _workdays = new List<Workday>();
        }

        public Employee(string firstName, string lastName, decimal salary,
            Department department, Project project) : base()
        {
            ChangeName(firstName, lastName);
            ChangeSalary(salary);
            UpdateDepartment(department);
            UpdateProject(project);
            _workdays = new List<Workday>();
            _invoices = new List<Invoice>();
        }

        public void ChangeName(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                throw new ArgumentException(nameof(firstName), $"{ToString()} - First name is required!");
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException(nameof(lastName), $"{ToString()} - Last name is required!");
            }
            FirstName = firstName;
            LastName = lastName;
        }
        public void UpdateDepartment(Department department)
        {
            Department = department;
            DepartmentId = department.Id;
        }

        public void UpdateProject(Project project)
        {
            if (project == null || project.Id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(project.Id), $"{ToString()} - The argument is incorrect or null!");
            }
            Project = project;
            ProjectId = project.Id;
        }

        public void ChangeSalary(decimal salary)
        {
            if (salary < 0)
            {
                throw new ArgumentException(nameof(salary), $"{ToString()} - Salary cannot be negative!");
            }
            Salary = salary;
        }

        public decimal GetTotalAmountByDateRange(DateTime startDate, DateTime endDate)
        {
            int totalWorkingDays = startDate.GetWorkingDaysInRange(endDate);
            decimal dailyRate = Salary / totalWorkingDays;
            decimal hourlyRate = dailyRate / (decimal)normalWorkdayHours;
            double hoursAmount = 0;
            decimal totalAmount = 0;

            foreach (var workday in _workdays)
            {
               if (workday.Date > startDate && workday.Date < endDate)
               {
                   hoursAmount += workday.Hours;
               }
            }

            bool isOvertime = (hoursAmount / totalWorkingDays) > normalWorkdayHours ? true : false;
            if (isOvertime)
            {
                double overtimeHours = hoursAmount - (totalWorkingDays * normalWorkdayHours);
                totalAmount += ((decimal)overtimeHours * hourlyRate * overtimeMultiplier);
                totalAmount += (decimal)(hoursAmount - overtimeHours) * hourlyRate;
            }
            else
            {
                totalAmount += (decimal)hoursAmount * hourlyRate;
            }

            return totalAmount;
        }

        public void AddWorkday(Workday workday)
        {
            if (workday == null)
            {
                throw new ArgumentNullException(nameof(workday), "Workday is null!");
            }
            _workdays.Add(workday);
        }
    }
}
