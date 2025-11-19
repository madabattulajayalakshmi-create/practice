using MyApp.Core.Entities;
using MyApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    public  interface IEmployeeLeaveRepository
    {
        Task<IEnumerable<EmployeeLeaveEntity>> GetLeavesByEmployeeIdAsync(Guid employeeId);
        Task<EmployeeLeaveEntity?> GetLeaveByIdAsync(Guid leaveId);
        Task<EmployeeLeaveEntity> AddLeaveAsync(EmployeeLeaveEntity leave);
        Task<EmployeeLeaveEntity> UpdateLeaveAsync(Guid leaveId, EmployeeLeaveEntity leave);
        Task<bool> DeleteLeaveAsync(Guid leaveId);
        Task<EmployeeLeaveEntity?> UpdateLeaveStatusAsync(Guid leaveId, EmployeeLeaveStatus status);
    }
}
