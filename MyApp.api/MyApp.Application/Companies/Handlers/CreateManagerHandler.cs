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
{// Application/Managers/Handlers/CreateManagerHandler.cs
    public class CreateManagerHandler : ICommandHandler<CreateManagerCommand>
    {
        private readonly ICompanyRepository _companyRepo;

        public CreateManagerHandler(ICompanyRepository companyRepo)
        {
            _companyRepo = companyRepo;
        }

        public async Task HandleAsync(CreateManagerCommand command)
        {
            var company = await _companyRepo.GetByIdAsync(command.Dto.CompanyId);
            if (company == null)
                throw new Exception("Company not found");

            var manager = new Manager
            {
                FullName = command.Dto.FullName,
                Role = command.Dto.Role,
                Experience = command.Dto.Experience,
                CompanyId = company.Id
            };
            
            await _companyRepo.AddManagerAsync(manager); // Add this method to persist changes

        }
    }

}
