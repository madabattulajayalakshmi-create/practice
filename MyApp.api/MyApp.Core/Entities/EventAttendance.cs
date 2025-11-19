using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    // Domain/Entities/EventAttendance.cs
    public class EventAttendance
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public Guid EmployeeId { get; set; }
        public bool Acknowledged { get; set; }
        public Event Event { get; set; }
        public Employee Employee { get; set; }
        public bool Attended { get; set; }
   

    }

}
