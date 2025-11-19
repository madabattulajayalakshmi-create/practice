using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    // Domain/Entities/Event.cs
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        [JsonIgnore]

        public ICollection<EventAttendance> Attendances { get; set; }
    }

}
