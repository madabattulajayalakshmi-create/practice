using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Email
{
    public class AttachmentDto
    {
        public string FileName { get; set; } = default!;
        public byte[] FileContent { get; set; } = default!;
    }

}
