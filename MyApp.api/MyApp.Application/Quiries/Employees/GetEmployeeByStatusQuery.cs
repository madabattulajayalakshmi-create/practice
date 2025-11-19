using MediatR;
using MyApp.Application.Quiries.Employees;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Employees
{
  public  record GetEmployeeByStatusQuery(string Status) : IRequest<EmployeeEntity>;

}
