using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Enums;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Commands
{

    public record UpdateEmployeeStatusCommand(Guid EmployeeId, EmployeeStatus employeeStatus)
     : IRequest<EmployeeEntity>;
    public class UpdateEmployeeStatusCommandHandler(IEmployeeRepository employeeRepository)
        : IRequestHandler<UpdateEmployeeStatusCommand, EmployeeEntity>
    {
        public async Task<EmployeeEntity> Handle(UpdateEmployeeStatusCommand request, CancellationToken cancellationToken)
        {
            return await employeeRepository.UpdateEmployeeStatusAsync(request.EmployeeId, request.employeeStatus);
        }
    }
}
