using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int CompanyId { get; set; }
        [JsonIgnore]
        public Company Company { get; set; } = null!;

        public Role Role { get; set; }

        public int Experience { get; set; }


    }
   

}
