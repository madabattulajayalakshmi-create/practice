using Microsoft.EntityFrameworkCore;
using MyApp.Core.Entities;
using MyApp.Core.Enums;
using MyApp.Core.Interfaces;
using MyApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{
    public class EmployeeLeaveRepository : IEmployeeLeaveRepository
    {
        private readonly AppDbContext dbContext;

        public EmployeeLeaveRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

   

        // Get leaves for a specific employee
        public async Task<IEnumerable<EmployeeLeaveEntity>> GetLeavesByEmployeeIdAsync(Guid employeeId)
        {
            return await dbContext.EmployeeLeaves
                .Where(l => l.EmployeeId == employeeId)
                .ToListAsync();
  
        }

        // Get leave by Id
        public async Task<EmployeeLeaveEntity?> GetLeaveByIdAsync(Guid leaveId)
        {
            return await dbContext.EmployeeLeaves.FindAsync(leaveId);
        }

        // Add new leave
        public async Task<EmployeeLeaveEntity> AddLeaveAsync(EmployeeLeaveEntity leave)
        {
            leave.Id = Guid.NewGuid();
            dbContext.EmployeeLeaves.Add(leave);

            // Optional: update employee leave count
            var employee = await dbContext.Employees.FindAsync(leave.EmployeeId);
            if (employee != null)
            {
                employee.LeaveCount = await dbContext.EmployeeLeaves.CountAsync(l => l.EmployeeId == employee.Id) + 1;
            }

            await dbContext.SaveChangesAsync();
            return leave;
        }

        // Update leave
        public async Task<EmployeeLeaveEntity> UpdateLeaveAsync(Guid leaveId, EmployeeLeaveEntity leave)
        {
            var existingLeave = await dbContext.EmployeeLeaves.FirstOrDefaultAsync(l => l.Id == leaveId);
            if (existingLeave != null)
            {
                existingLeave.StartDate = leave.StartDate;
                existingLeave.EndDate = leave.EndDate;
                existingLeave.LeaveType = leave.LeaveType;
                existingLeave.Reason = leave.Reason;
                existingLeave.Status = leave.Status;
            }
            await dbContext.SaveChangesAsync();
            return existingLeave;
        }


        public async Task<EmployeeLeaveEntity?> UpdateLeaveStatusAsync(Guid leaveId, EmployeeLeaveStatus status)
        {
            var existingLeave = await dbContext.EmployeeLeaves.FirstOrDefaultAsync(l => l.Id == leaveId);

            if (existingLeave == null)
                return null;

            // ✅ Only update the status field
            existingLeave.Status = (EmployeeLeaveStatus?)status;

            await dbContext.SaveChangesAsync();
            return existingLeave;
        }

        // Delete leave
        public async Task<bool> DeleteLeaveAsync(Guid leaveId)
        {
            var leave = await dbContext.EmployeeLeaves.FirstOrDefaultAsync(l => l.Id == leaveId);
            if (leave != null)
            {
                dbContext.EmployeeLeaves.Remove(leave);

                // Optional: update employee leave count
                var employee = await dbContext.Employees.FindAsync(leave.EmployeeId);
                if (employee != null)
                {
                    employee.LeaveCount = await dbContext.EmployeeLeaves.CountAsync(l => l.EmployeeId == employee.Id) - 1;
                }

                return await dbContext.SaveChangesAsync() > 0;
            }
            return false;
        }
    }
}
