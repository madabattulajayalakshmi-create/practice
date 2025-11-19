using MyApp.Application.Common;
using MyApp.Application.Employees.Commands;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Employees.Handlers
{
    public class DeleteEmployeeHandler : ICommandHandler<DeleteEmployeeCommand, bool>
    {
        private readonly IEmployeeRepository _employeeRepository;

        public DeleteEmployeeHandler(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<bool> HandleAsync(DeleteEmployeeCommand command)
        {
            return await _employeeRepository.DeleteEmployeeAsync(command.EmployeeId);
        }
    }

}
