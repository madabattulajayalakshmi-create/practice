using MyApp.Application.Common;
using MyApp.Application.Companies.Commands;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Handlers
{
    // Application/Companies/Handlers/UpdateCompanyHandler.cs
    public class UpdateCompanyHandler : ICommandHandler<UpdateCompanyCommand>
    {
        private readonly ICompanyRepository _repo;

        public UpdateCompanyHandler(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task HandleAsync(UpdateCompanyCommand command)
        {
            var company = await _repo.GetByIdAsync(command.Dto.Id);
            if (company == null)
                throw new Exception("Company not found");

            company.Name = command.Dto.Name;
            await _repo.UpdateAsync(company);
        }
    }
}
