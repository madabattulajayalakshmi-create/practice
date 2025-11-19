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


    public class GetAllCompanyHandler : IQueryHandler<GetAllCompanyQuery, IEnumerable<Company>>
    {
        private readonly ICompanyRepository _repo;

        public GetAllCompanyHandler(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Company>> HandleAsync(GetAllCompanyQuery query)
        {
            return await _repo.GetAllAsync();
        }
    }
}
    

