using MyApp.Core.DTOs.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Events
{
    public class EventDetailsDto
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public int AttendedEmployeesTotalAttendees { get; set; }
        public int AcknowledgedEmployeesTotalAttendees { get; set; }
        public int MaleCount { get; set; }
        public int FemaleCount { get; set; }
        public List<EmployeeDto> AcknowledgedEmployees { get; set; }
        public List<EmployeeDto> AttendedEmployees { get; set; }

    }
}
