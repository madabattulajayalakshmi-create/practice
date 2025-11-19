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
    public class GetEmployeeByNameQueryHandler(IEmployeeRepository employeeRepository)
        : IRequestHandler<GetEmployeeByNameQuery, Employee>
    {
        public async Task<Employee?> Handle(GetEmployeeByNameQuery request, CancellationToken cancellationToken)
        {
            return await employeeRepository.GetByNameAsync(request.name);
        }
    }
}
