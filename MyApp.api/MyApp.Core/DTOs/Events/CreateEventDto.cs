using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Events
{
    public class CreateEventDto
    {
       
        public string Title { get; set; }

        public DateTime Date { get; set; }
    }

}
