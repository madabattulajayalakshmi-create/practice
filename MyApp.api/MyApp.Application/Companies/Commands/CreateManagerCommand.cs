using MyApp.Application.Common;
using MyApp.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Commands
{
    // Application/Managers/Commands/CreateManagerCommand.cs
    public class CreateManagerCommand : ICommand
    {
        public CreateManagerDto Dto { get; }

        public CreateManagerCommand(CreateManagerDto dto)
        {
            Dto = dto;
        }
    }
}
