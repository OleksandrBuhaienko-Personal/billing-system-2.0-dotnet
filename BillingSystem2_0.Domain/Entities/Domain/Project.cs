using BillingSystem2_0.Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class Project : BaseEntity
    {
        // Initialized here so every constructor gets a list (the named constructor never set it).
        private List<Employee> _employees = [];

        public string Name { get; private set; }
        public virtual IReadOnlyCollection<Employee> Employees
        {
            get
            {
                return _employees;
            }
            private set
            {
                if (value != null)
                {
                    _employees = value.ToList();
                }
            }
        }

        public Project() : base()
        {
        }
        public Project(string name, IReadOnlyCollection<Employee>? employees = null) : base()
        {
            ChangeProjectName(name);
            if (employees != null)
            {
                AddEmployees(employees.ToList());
            }
        }

        public string ChangeProjectName(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            {
                throw new ArgumentNullException(nameof(name), $"{ToString()} - Project name is incorrect or null!");
            }
            Name = name;
            return Name;
        }

        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), $"{ToString()} - Employee object is null!");
            }
            var isExists = _employees.Any(e => e.Id == employee.Id);
            if (isExists == true)
            {
                throw new ArgumentException($"{ToString()} - This employee is already exists in {Name} project!");
            }
            _employees.Add(employee);
            employee.UpdateProject(this);
        }

        public void RemoveEmployee(Guid id)
        {
            if(id == null || id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id), $"{ToString()} - The argument is incorrect or null!");
            }
            var employee = _employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
            {
                throw new ArgumentException(nameof(employee), $"{ToString()} - Employee does not exist in the list.");
            }
            _employees.Remove(employee);
        }

        public void AddEmployees(List<Employee> employees)
        {
            if (employees == null)
            {
                throw new ArgumentNullException(nameof(employees), $"{ToString()} - Argument is null here!");
            }
            foreach (var employee in employees)
            {
                AddEmployee(employee);
            }
        }
    }
}
