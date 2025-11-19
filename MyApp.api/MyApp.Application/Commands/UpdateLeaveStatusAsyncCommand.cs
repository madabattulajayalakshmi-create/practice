using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Enums;
using MyApp.Core.Interfaces;

namespace MyApp.Application.Commands
{
    public record UpdateLeaveStatusCommand(Guid LeaveId, EmployeeLeaveStatus Status)
       : IRequest<EmployeeLeaveEntity>;

    // Handler
    public class UpdateLeaveStatusCommandHandler(IEmployeeLeaveRepository employeeLeaveRepository)
        : IRequestHandler<UpdateLeaveStatusCommand, EmployeeLeaveEntity>
    {
        public async Task<EmployeeLeaveEntity> Handle(UpdateLeaveStatusCommand request, CancellationToken cancellationToken)
        {
            var updatedLeave = await employeeLeaveRepository.UpdateLeaveStatusAsync(request.LeaveId, request.Status);
            return updatedLeave!;
        }
    }
}
