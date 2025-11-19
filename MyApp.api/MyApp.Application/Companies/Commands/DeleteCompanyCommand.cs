using MyApp.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Commands
{
    // Application/Companies/Commands/DeleteCompanyCommand.cs
    public class DeleteCompanyCommand : ICommand
    {
        public int CompanyId { get; }

        public DeleteCompanyCommand(int companyId)
        {
            CompanyId = companyId;
        }
    }
}
