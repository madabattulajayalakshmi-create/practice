using MyApp.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Employees.Commands
{
    public class DeleteEmployeeCommand : ICommand<bool>
    {
        public Guid EmployeeId { get; }

        public DeleteEmployeeCommand(Guid employeeId)
        {
            EmployeeId = employeeId;
        }
    }

}
