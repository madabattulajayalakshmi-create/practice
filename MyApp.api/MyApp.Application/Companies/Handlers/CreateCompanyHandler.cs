using MyApp.Application.Common;
using MyApp.Application.Companies.Commands;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Handlers
{
    public class CreateCompanyHandler : ICommandHandler<CreateCompanyCommand>
    {
        private readonly ICompanyRepository _repo;

        public CreateCompanyHandler(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task HandleAsync(CreateCompanyCommand command)
        {
            var company = new Company { Name = command.Name };
            await _repo.AddAsync(company);
        }
    }

}
