using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class EmailAttribute
    {
        public Guid Id { get; set; }
        public Guid EmailMessageId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        [JsonIgnore]
        public EmailMessage EmailMessage { get; set; }
        [NotMapped]

        public object Subject { get; set; }
        [NotMapped]
        public object Name { get; set; }
        [NotMapped]
        public object Body { get; set; }
    }

}
