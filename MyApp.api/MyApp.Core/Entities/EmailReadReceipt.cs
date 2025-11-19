using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class EmailReadReceipt
    {
        public Guid Id { get; set; }
        public Guid EmailMessageId { get; set; }
        public string Recipient { get; set; }
        public DateTime ReadAt { get; set; }
        [JsonIgnore]
        public EmailMessage EmailMessage { get; set; }
    }

}
