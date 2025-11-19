using MyApp.Application.Common;
using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Queries
{
    // Application/Managers/Queries/GetAllManagersQuery.cs
    public class GetAllManagersQuery : IQuery<IEnumerable<Manager>>
    {
        public GetAllManagersQuery() { }
    }
}
