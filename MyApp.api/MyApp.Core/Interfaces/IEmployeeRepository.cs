using MyApp.Core.Entities;
using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetEmployees();
         Task<Employee> GetEmployeesById(Guid id);
        Task<Employee?> GetByStatusAsync(string status);

         Task<IEnumerable<Employee>> GetEmployeesByPhone(string name);

        Task<Employee> UpdateEmployeeStatusAsync(Guid employeeId, EmployeeStatus employeeStatus);
        Task<Employee> AddEmployeeAsync(Employee entity);
        Task<Employee> UpdateEmployeeAsync(Guid employeeId, Employee entity);
        Task<bool> DeleteEmployeeAsync(Guid employeeId);
        Task<Employee?> GetByNameAsync(string name);
    }




} 
