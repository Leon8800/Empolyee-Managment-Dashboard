using EmployeeManagement.Models;
using System.Collections.Generic;
using System.Linq;

namespace Empolyee_Managment_Dashboard.Services 
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees;

        public EmployeeService()
        {
           
            _employees = new List<Employee>
            {
                new Employee { Name = "Mostasim", Salary = 50000, Department = "softaware engineer", Status = "Active" },
                new Employee { Name = "Leon", Salary = 65000, Department = "IT", Status = "Active" },
                new Employee { Name = "Brown", Salary = 45000, Department = "Finance", Status = "Inactive" }
            };
        }

        public List<Employee> GetAllEmployees() => _employees.OrderBy(e => e.Id).ToList();

        public void AddEmployee(Employee employee)
        {
            _employees.Add(employee);
        }

        public void UpdateEmployee(Employee updatedEmployee)
        {
            var existingEmployee = _employees.FirstOrDefault(e => e.Id == updatedEmployee.Id);
            if (existingEmployee != null)
            {
                existingEmployee.Name = updatedEmployee.Name;
                existingEmployee.Salary = updatedEmployee.Salary;
                existingEmployee.Department = updatedEmployee.Department;
                existingEmployee.Status = updatedEmployee.Status;
            }
        }

        public void DeleteEmployee(int id)
        {
            _employees.RemoveAll(e => e.Id == id);
        }

        public Employee GetEmployeeById(int id)
        {
            return _employees.FirstOrDefault(e => e.Id == id);
        }
    }
}