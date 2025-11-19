using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Email
{
    public class EmailAttributeDto
    {
        public string Key { get; set; } = default!;
        public string Value { get; set; } = default!;
        public object Subject { get; set; }
        public object Name { get; set; }
        public object Body { get; set; }
    }

}
