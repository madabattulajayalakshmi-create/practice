using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace MyApp.Core.Entities
{
    public class EmployeeLeaveEntity
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        [JsonIgnore]
        public EmployeeEntity? Employee { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Enum stored as string in database
        public LeaveType LeaveType { get; set; }

        public string? Reason { get; set; }
        public EmployeeLeaveStatus? Status { get; set; } // e.g., Pending / Approved 
    }
}
