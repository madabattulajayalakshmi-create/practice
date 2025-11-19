using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs
{
    public class PatchCompanyDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }



        // You can add more optional fields here
        // public List<ManagerPatchDto>? Managers { get; set; }
    }
}
