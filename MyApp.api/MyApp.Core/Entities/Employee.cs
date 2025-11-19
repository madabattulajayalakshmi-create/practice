using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class Employee
    {
        public Guid Id {get; set;}
        public string? Name {get; set;}
        public string? Email {get; set;}
        public string? Phone {get; set;}
        public string? Gender { get; set; }
        // Enum stored as string in database
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

        public int LeaveCount { get; set; }

        public ICollection<EmployeeLeaveEntity>? Leaves { get; set; }
        [JsonIgnore]
        public ICollection<EventAttendance> EventAttendances { get; set; } 


    }
}
