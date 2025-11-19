using MyApp.Application.Employees.Commands;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MyApp.Application.Common;
namespace MyApp.Application.Employees.Handlers
{
    public class AddEmployeeCommandHandler : ICommandHandler<AddEmployeeCommand, Employee>
    {
        private readonly IEmployeeRepository _employeeRepository;

        public AddEmployeeCommandHandler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<Employee> HandleAsync(AddEmployeeCommand command)
        {
            var dto = command.EmployeeDto;

            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
            };

            return await _employeeRepository.AddEmployeeAsync(employee);
        }
    }


}
