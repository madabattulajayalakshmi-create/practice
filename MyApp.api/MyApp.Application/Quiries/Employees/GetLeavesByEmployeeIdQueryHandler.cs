using MediatR;
using MyApp.Core.DTOs.Employee;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Employees
{
    public class GetLeavesByEmployeeIdQueryHandler(IEmployeeLeaveRepository employeeLeaveRepository)
          : IRequestHandler<GetLeavesByEmployeeIdQuery, EmployeeLeavesResponse>
    {
        public async Task<EmployeeLeavesResponse> Handle(GetLeavesByEmployeeIdQuery request, CancellationToken cancellationToken)
        {
            var leaves = await employeeLeaveRepository.GetLeavesByEmployeeIdAsync(request.EmployeeId);

            var response = new EmployeeLeavesResponse
            {
                EmployeeId = request.EmployeeId,
                TotalLeaves = leaves.Count(),
                Leaves = leaves.Select(l => new EmployeeLeaveDto
                {
                    Id = l.Id,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    LeaveType = l.LeaveType.ToString(),
                    Reason = l.Reason,
                    Status = (Core.Enums.EmployeeLeaveStatus)l.Status
                }).ToList()
            };

            return response;
        }
    }
}
