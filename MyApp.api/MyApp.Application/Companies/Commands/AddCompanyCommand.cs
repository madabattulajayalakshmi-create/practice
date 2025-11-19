using MediatR;
using MyApp.Core.DTOs;
using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Commands
{
    public record AddCompanyCommand(ComanyDTO CompanyDto) : IRequest<Company>
    {
        private Company company;

       
    }
}
