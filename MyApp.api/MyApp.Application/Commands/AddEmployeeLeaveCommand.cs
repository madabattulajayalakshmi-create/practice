using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Commands
{
 


    public record AddEmployeeLeaveCommand(EmployeeLeaveEntity EmployeeLeave) : IRequest<EmployeeLeaveEntity>;


    public class AddEmployeeLeaveCommandHandler(IEmployeeLeaveRepository employeeLeaveRepository, IPublisher mediator)
        : IRequestHandler<AddEmployeeLeaveCommand, EmployeeLeaveEntity>
    {
        public async Task<EmployeeLeaveEntity> Handle(AddEmployeeLeaveCommand request, CancellationToken cancellationToken)
        {
            var user = await employeeLeaveRepository.AddLeaveAsync(request.EmployeeLeave);
            return user;
        }
    }
}
