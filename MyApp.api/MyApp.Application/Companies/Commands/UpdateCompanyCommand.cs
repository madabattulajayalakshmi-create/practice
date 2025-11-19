using MyApp.Application.Common;
using MyApp.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Commands
{
    // Application/Companies/Commands/UpdateCompanyCommand.cs
    public class UpdateCompanyCommand : ICommand
    {
        public UpdateCompanyDto Dto { get; }

        public UpdateCompanyCommand(UpdateCompanyDto dto)
        {
            Dto = dto;
        }
    }
}
