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
        Task<IEnumerable<EmployeeEntity>> GetEmployees();
         Task<EmployeeEntity> GetEmployeesById(Guid id);
        Task<EmployeeEntity?> GetByStatusAsync(string status);

         Task<IEnumerable<EmployeeEntity>> GetEmployeesByPhone(string name);

        Task<EmployeeEntity> UpdateEmployeeStatusAsync(Guid employeeId, EmployeeStatus employeeStatus);
        Task<EmployeeEntity> AddEmployeeAsync(EmployeeEntity entity);
        Task<EmployeeEntity> UpdateEmployeeAsync(Guid employeeId, EmployeeEntity entity);
        Task<bool> DeleteEmployeeAsync(Guid employeeId);
        Task<EmployeeEntity?> GetByNameAsync(string name);
    }




} 
