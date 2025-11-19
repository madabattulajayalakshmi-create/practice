using MyApp.Application.Common;
using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Queries
{


    public class GetAllCompanyQuery : IQuery<IEnumerable<Company>>
    {

        public GetAllCompanyQuery() { }
    }
}
