using MyApp.Application.Common;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries
{
    public class GetAllCompaniesQueryHandler : IQueryHandler<GetAllCompaniesQuery, List<Company>>
    {
        private readonly ICompanyRepository _repository;

        public GetAllCompaniesQueryHandler(ICompanyRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Company>> Handle(GetAllCompaniesQuery query)
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<Company>> HandleAsync(GetAllCompaniesQuery query)
        {
            return await _repository.GetAllAsync();
        }
    }
}
