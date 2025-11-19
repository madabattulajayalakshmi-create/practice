using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Enums
{
    public enum EmployeeLeaveStatus
    {
        [Description("Pending Approval")]
        Pending,

        [Description("Approved Leave")]
        Approved,

        [Description("Rejected Leave")]
        Rejected
    }
}
