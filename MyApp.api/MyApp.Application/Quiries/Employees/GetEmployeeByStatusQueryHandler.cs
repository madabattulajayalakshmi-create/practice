using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Employees
{
    public class GetEmployeeByStatusQueryHandler(IEmployeeRepository employeeRepository)
    : IRequestHandler<GetEmployeeByStatusQuery, Employee>
    {
        public async Task<Employee> Handle(GetEmployeeByStatusQuery request, CancellationToken cancellationToken)
        {
            return await employeeRepository.GetByStatusAsync(request.Status);
        }


    }
}
