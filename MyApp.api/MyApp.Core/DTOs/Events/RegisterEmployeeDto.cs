using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Events
{
    public class RegisterEmployeeDto
    {
        [Required]
        public int EventId { get; set; }

        [Required]
        public Guid EmployeeId { get; set; }
    }

}
