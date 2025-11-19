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
    public class GetEmployeeByPhoneQueryHandler(IEmployeeRepository employeeRepository)
            : IRequestHandler<GetEmployeeByPhoneQuery, IEnumerable<EmployeeEntity>>
    {
        public async Task<IEnumerable<EmployeeEntity>> Handle(GetEmployeeByPhoneQuery request, CancellationToken cancellationToken)
        {
            return await employeeRepository.GetEmployeesByPhone(request.phone);
        }
    }
}
