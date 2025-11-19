using MediatR;
using MyApp.Core.DTOs.Employee;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;

namespace MyApp.Application.Quiries.Employees
{
    public record GetLeavesByEmployeeIdQuery(Guid EmployeeId) : IRequest<EmployeeLeavesResponse>;

   
}
