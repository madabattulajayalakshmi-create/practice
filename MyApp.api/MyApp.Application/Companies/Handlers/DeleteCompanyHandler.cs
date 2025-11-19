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
    // Application/Companies/Handlers/DeleteCompanyHandler.cs
    public class DeleteCompanyHandler : ICommandHandler<DeleteCompanyCommand>
    {
        private readonly ICompanyRepository _repo;

        public DeleteCompanyHandler(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task HandleAsync(DeleteCompanyCommand command)
        {
            var company = await _repo.GetByIdAsync(command.CompanyId);
            if (company == null)
                throw new Exception("Company not found");

            await _repo.DeleteAsync(company);
        }
    }
}
