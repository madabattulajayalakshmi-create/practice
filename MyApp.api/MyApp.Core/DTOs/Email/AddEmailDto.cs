using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Email
{
    public class AddEmailDto
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Cc { get; set; }
        public string Header { get; set; }
        public string Content { get; set; }
        public List<EmailAttributeDto> Attributes { get; set; }
        public List<AttachmentDto> Attachments { get; set; }
    }
}
