using MyApp.Application.Common;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Handlers
{
    public class CreateCompanyWithManagerHandler : ICommandHandler<CreateCompanyWithManagerCommand>
    {
        private readonly ICompanyRepository _companyRepo;

        public CreateCompanyWithManagerHandler(ICompanyRepository companyRepo)
        {
            _companyRepo = companyRepo;
        }

        public async Task HandleAsync(CreateCompanyWithManagerCommand command)
        {
            var manager = new Manager
            {
                FullName = command.Dto.ManagerFullName,
                Role = command.Dto.Role,
                Experience = command.Dto.Experience
            };

            var company = new Company
            {
                Name = command.Dto.CompanyName,
                Managers = new List<Manager> { manager }
            };

            await _companyRepo.AddAsync(company);
        }
    }
}
