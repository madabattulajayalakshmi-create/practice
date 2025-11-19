using MyApp.Application.Common;
using MyApp.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Handlers
{
   public class CreateCompanyWithManagerCommand : ICommand
{
    public CreateCompanyWithManagerDto Dto { get; }

    public CreateCompanyWithManagerCommand(CreateCompanyWithManagerDto dto)
    {
        Dto = dto;
    }
}
}
