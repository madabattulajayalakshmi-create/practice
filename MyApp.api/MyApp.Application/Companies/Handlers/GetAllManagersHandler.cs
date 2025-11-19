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
    // Application/Managers/Handlers/GetAllManagersHandler.cs
    public class GetAllManagersHandler : IQueryHandler<GetAllManagersQuery, IEnumerable<Manager>>
    {
        private readonly ICompanyRepository _repo;

        public GetAllManagersHandler(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Manager>> HandleAsync(GetAllManagersQuery query)
        {
            return await _repo.GetAllManagerAsync();
        }
    }
}
