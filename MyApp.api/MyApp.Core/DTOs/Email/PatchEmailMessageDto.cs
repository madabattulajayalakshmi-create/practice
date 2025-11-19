using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Email
{

    public class PatchEmailMessageDto
    {
        public Guid Id { get; set; }

        public string? From { get; set; }
        public string? To { get; set; }
        public string? Cc { get; set; }
        public string? Header { get; set; }
        public string? Content { get; set; }
        public DateTime? SentDate { get; set; }
        public string? Status { get; set; }

        public Guid? TemplateId { get; set; }
    }
}
