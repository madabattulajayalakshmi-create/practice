using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class EmailArchive
    {
        public Guid Id { get; set; }
        public Guid EmailMessageId { get; set; }
        public DateTime ArchivedAt { get; set; }
        public EmailMessage EmailMessage { get; set; }
    }


}
