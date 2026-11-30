using BillingSystem2_0.Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class Department : BaseEntity
    {
        // Initialized here so every constructor gets a list (the named constructor never set it).
        private List<Employee> _employees = [];

        public string Name { get; private set; }
        public virtual IReadOnlyCollection<Employee> Employees
        {
            get
            {
                return _employees.AsReadOnly();
            }
        }
        
        public Department() : base()
        {
        }
        public Department(string name, IReadOnlyCollection<Employee>? employees = null) : base()
        {
            ChangeDepartmentName(name);
            if (employees != null)
            {
                AddEmployees(employees.ToList());
            }
        }

        public void ChangeDepartmentName(string name)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(nameof(name), $"{ToString()} - Name is incorrect or null!");
            }
            if(name.Length < 2)
            {
                throw new ArgumentException(nameof(name), $"{ToString()} - Name is too short!");
            }
            Name = name;
        }
        public void AddEmployee(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), $"{ToString()} - Object is null here!");
            }
            var isExists = _employees.Any(e => e.Id == employee.Id);
            if (isExists == true)
            {
                throw new ArgumentException(nameof(employee), $"{ToString()} - This employee is already exists in {Name} department!");
            }
            _employees.Add(employee);
            employee.UpdateDepartment(this);
        }
        public void RemoveEmployee(Guid id)
        {
            var employee = _employees.FirstOrDefault(e => e.Id == id);

            if (employee == null)
            {
                throw new ArgumentException(nameof(id), $"{ToString()} - Employee with Id: {id} does not exist in the list.");
            }
            _employees.Remove(employee);
        }
        public void AddEmployees(IReadOnlyCollection<Employee> employees)
        {
            if(employees == null)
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
