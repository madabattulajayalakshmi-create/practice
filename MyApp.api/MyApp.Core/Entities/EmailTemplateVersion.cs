using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    
    public class EmailTemplateVersion
    {
        public Guid Id { get; set; }
        public Guid TemplateId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime CreatedAt { get; set; }
        [JsonIgnore]
        public EmailTemplate Template { get; set; }
    }


}
