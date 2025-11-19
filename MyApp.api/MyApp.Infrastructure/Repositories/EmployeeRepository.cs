using Microsoft.EntityFrameworkCore;
using MyApp.Core.Entities;
using MyApp.Core.Enums;
using MyApp.Core.Interfaces;
using MyApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{
    public class EmployeeRepository(AppDbContext dbContext) : IEmployeeRepository
    {
        public async Task<IEnumerable<EmployeeEntity>> GetEmployees()
        {
            return await dbContext.Employees.Include(e => e.Leaves) .ToListAsync();
        }

        public async Task<EmployeeEntity> GetEmployeesById(Guid id)
        {
            return await dbContext.Employees.Include(e => e.Leaves) .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<EmployeeEntity> AddEmployeeAsync(EmployeeEntity entity)
        {
            entity.Id = Guid.NewGuid();
            dbContext.Employees.Add(entity);
            await dbContext.SaveChangesAsync();
            return entity;

        }

        public async Task<EmployeeEntity> UpdateEmployeeAsync(Guid employeeId, EmployeeEntity entity)
        {
            var employee = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == employeeId);
            if (employee is not null)
            {
                employee.Name = entity.Name;
                employee.Email = entity.Email;
                employee.Phone = entity.Phone;
            }
            await dbContext.SaveChangesAsync();
            return employee;

        }
        public async Task<EmployeeEntity> UpdateEmployeeStatusAsync(Guid employeeId, EmployeeStatus EmployeeStatus)
        {
            var employee = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == employeeId);
            if (employee is not null)
            {
                employee.Status = EmployeeStatus;
            }
            await dbContext.SaveChangesAsync();
            return employee;
        }


        public async Task<bool> DeleteEmployeeAsync(Guid employeeId)
        {
            var employee = await dbContext.Employees.FirstOrDefaultAsync(x => x.Id == employeeId);
            if (employee is not null)
            {
                dbContext.Employees.Remove(employee);
                return await dbContext.SaveChangesAsync() > 0;
            }

            return false; 
        }

        public async Task<IEnumerable<EmployeeEntity>> GetEmployeesByName(string name)
        {
            var employee = await dbContext.Employees.Where(e=> e.Name == name).ToListAsync();
            if (employee is not null) {
                return employee;
            }
            return employee;
                    
        }
        
        public async Task<IEnumerable<EmployeeEntity>> GetEmployeesByPhone(string phone)
        {
            var employee = await dbContext.Employees.Where(e => e.Phone == phone).ToListAsync();
            if (employee is not null)
            {
                return employee;
            }
            return employee;
        }

        public async Task<EmployeeEntity?> GetByNameAsync(string name)
        {
            return await dbContext.Employees
           .FirstOrDefaultAsync(e => e.Name == name);

        }
        public async Task<EmployeeEntity?> GetByStatusAsync(string status)
        {
            if (!Enum.TryParse<EmployeeStatus>(status, true, out var parsedStatus))
            {
                return null; // or throw an exception if invalid input should be rejected
            }

            return await dbContext.Employees
                .FirstOrDefaultAsync(e => e.Status == parsedStatus);
        }

  
    }

}
