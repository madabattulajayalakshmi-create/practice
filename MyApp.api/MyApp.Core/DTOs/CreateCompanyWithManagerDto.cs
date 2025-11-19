using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs
{
    public class CreateCompanyWithManagerDto
    {
        public string CompanyName { get; set; } = string.Empty;

        public string ManagerFullName { get; set; } = string.Empty;
        public Role Role { get; set; }
        public int Experience { get; set; }
    }
}
