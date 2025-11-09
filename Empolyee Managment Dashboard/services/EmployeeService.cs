using EmployeeManagement.Models;
using System.Collections.Generic;

namespace Empolyee_Managment_Dashboard.Services 
{
    
    public interface IEmployeeService
    {
        List<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(int id);
    }
}