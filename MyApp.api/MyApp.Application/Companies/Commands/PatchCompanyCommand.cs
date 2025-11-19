using MyApp.Application.Common;
using MyApp.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Commands
{
    public class PatchCompanyCommand: ICommand
    {
        public int Id { get; }
        public string? Name { get; }

        public PatchCompanyCommand(PatchCompanyDto dto)
        {
            Id = dto.Id;
            Name = dto.Name;
        }
    }

}
