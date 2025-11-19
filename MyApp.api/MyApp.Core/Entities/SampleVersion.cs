using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class SampleVersion
    {
        public int Id { get; set; }
        public string VersionName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public int SampleId { get; set; }
        public Sample Sample { get; set; } = null!;
    }

}
