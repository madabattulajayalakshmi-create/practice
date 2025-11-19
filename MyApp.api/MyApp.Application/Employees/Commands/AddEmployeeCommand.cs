using MediatR;
using MyApp.Application.Common;
using MyApp.Core.DTOs.Employee;
using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Employees.Commands
{

    public class AddEmployeeCommand : ICommand<Employee>

    {
        public AddEmployeeDto EmployeeDto { get; }

        public AddEmployeeCommand(AddEmployeeDto employeeDto)
        {
            EmployeeDto = employeeDto;
        }
    }

}
