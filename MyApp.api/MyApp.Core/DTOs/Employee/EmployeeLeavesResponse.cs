using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.DTOs.Employee
{
    public class EmployeeLeavesResponse
    {
        public Guid EmployeeId { get; set; }
        public int TotalLeaves { get; set; }
        public List<EmployeeLeaveDto> Leaves { get; set; } = [];
    }
}
