using MyApp.Application.Common;
using MyApp.Core.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.commands
{
    public class RegisterEmployeeCommand : ICommand<bool>
    {
        public RegisterEmployeeDto Registration { get; }

        public RegisterEmployeeCommand(RegisterEmployeeDto registration)
        {
            Registration = registration;
        }
    }

}
