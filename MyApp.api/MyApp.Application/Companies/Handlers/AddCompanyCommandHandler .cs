using MediatR;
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
    public class AddCompanyCommandHandler : IRequestHandler<AddCompanyCommand, Company>
    {
        private readonly ICompanyRepository _companyRepository;

        public AddCompanyCommandHandler(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<Company> Handle(AddCompanyCommand request, CancellationToken cancellationToken)
        {
            var company = new Company
            {
                Name = request.CompanyDto.Name
            };

            await _companyRepository.AddAsync(company);
            return company;
        }

        public async Task Handle(AddCompanyCommand addCompanyCommand)
        {
            throw new NotImplementedException();
        }
    }
}
