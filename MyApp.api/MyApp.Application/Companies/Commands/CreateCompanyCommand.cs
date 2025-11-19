using MyApp.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Companies.Commands
{
    public class CreateCompanyCommand : ICommand
    {
        public string Name { get; set; } = string.Empty;
    }

}
