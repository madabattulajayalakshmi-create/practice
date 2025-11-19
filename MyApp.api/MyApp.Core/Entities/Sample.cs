using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class Sample
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<SampleVersion> Versions { get; set; } = new List<SampleVersion>();
    }
}
