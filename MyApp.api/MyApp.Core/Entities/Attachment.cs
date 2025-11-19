using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class Attachment
    {
        public Guid Id { get; set; }
        public Guid EmailMessageId { get; set; }
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
        [JsonIgnore]
        public EmailMessage EmailMessage { get; set; }
    }

}
