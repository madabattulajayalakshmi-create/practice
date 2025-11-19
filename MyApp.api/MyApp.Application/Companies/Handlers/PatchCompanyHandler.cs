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
    public class PatchCompanyHandler : ICommandHandler<PatchCompanyCommand>
    {
        private readonly ICompanyRepository _repository;

        public PatchCompanyHandler(ICompanyRepository repository)
        {
            _repository = repository;
        }

        public async Task HandleAsync(PatchCompanyCommand command)
        {
            var company = await _repository.GetByIdAsync(command.Id);
            if (company == null)
                throw new KeyNotFoundException("Company not found");

            if (command.Name is not null)
                company.Name = command.Name;

            await _repository.UpdateAsync(company);
        }
    }

}
