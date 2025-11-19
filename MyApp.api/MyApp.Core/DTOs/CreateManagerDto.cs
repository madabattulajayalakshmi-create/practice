using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs
{
    // Application/Managers/DTOs/CreateManagerDto.cs
    public class CreateManagerDto
    {
        public string FullName { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        public Role Role { get; set; }
        public int Experience { get; set; }
    }
}
