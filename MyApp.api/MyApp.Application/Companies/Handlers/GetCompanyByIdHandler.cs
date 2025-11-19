using MyApp.Application.Common;
using MyApp.Application.Companies.Queries;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Handlers
{
    public class GetCompanyByIdHandler : IQueryHandler<GetCompanyByIdQuery, Company?>
    {
        private readonly ICompanyRepository _repo;

        public GetCompanyByIdHandler(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task<Company?> HandleAsync(GetCompanyByIdQuery query)
        {
            return await _repo.GetByIdAsync(query.Id);
        }
    }

}
