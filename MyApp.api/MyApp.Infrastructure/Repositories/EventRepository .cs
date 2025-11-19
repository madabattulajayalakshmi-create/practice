using Microsoft.EntityFrameworkCore;
using MyApp.Core.DTOs.Employee;
using MyApp.Core.DTOs.Events;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using MyApp.Infrastructure.Data;

namespace MyApp.Infrastructure.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly AppDbContext _context;

        public EventRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<EventDetailsDto> GetEventDetailsWithJoinsAsync(int eventId)
        {
            var eventDetails = await (
                from e in _context.Events
                where e.Id == eventId
                join ea in _context.EventAttendances on e.Id equals ea.EventId into eaGroup
                from ea in eaGroup.DefaultIfEmpty()
                join emp in _context.Employees on ea.EmployeeId equals emp.Id into empGroup
                from emp in empGroup.DefaultIfEmpty()
                join l in _context.EmployeeLeaves on emp.Id equals l.EmployeeId into leaveGroup
                from l in leaveGroup
                    .Where(l => l.StartDate <= e.Date && l.EndDate >= e.Date)
                    .DefaultIfEmpty()
                select new
                {
                    Event = e,
                    Attendance = ea,
                    Employee = emp,
                    Leave = l
                })
                .GroupBy(x => x.Event.Id)
                .Select(g => new EventDetailsDto
                {
                    EventId = g.Key,
                    Title = g.First().Event.Title,
                    Date = g.First().Event.Date,
                    AttendedEmployeesTotalAttendees = g.Count(x => x.Attendance != null && x.Attendance.Attended),
                    AcknowledgedEmployeesTotalAttendees = g.Count(x => x.Attendance != null && x.Attendance.Acknowledged),
                    MaleCount = g.Count(x => x.Employee != null && x.Employee.Gender == "Male"),
                    FemaleCount = g.Count(x => x.Employee != null && x.Employee.Gender == "Female"),
                    AcknowledgedEmployees = g
                        .Where(x => x.Attendance != null && x.Attendance.Acknowledged)
                        .Select(x => new EmployeeDto
                        {
                            Id = x.Employee.Id,
                            Name = x.Employee.Name,
                            Gender = x.Employee.Gender,
                            Leave = x.Leave != null ? new LeaveDto
                            {
                                FromDate = x.Leave.StartDate,
                                ToDate = x.Leave.EndDate,
                                Reason = x.Leave.Reason,
                                Status = x.Leave.Status.ToString()
                            } : null
                        }).ToList(),
                    AttendedEmployees = g
                        .Where(x => x.Attendance != null && x.Attendance.Attended)
                        .Select(x => new EmployeeDto
                        {
                            Id = x.Employee.Id,
                            Name = x.Employee.Name,
                            Gender = x.Employee.Gender
                     
                        }).ToList(),
                })
                .FirstOrDefaultAsync();

            return eventDetails;
        }

        public async Task<Event> CreateEventAsync(CreateEventDto dto)
        {
            var newEvent = new Event
            {
                Title = dto.Title,
                Date = dto.Date
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();

            return newEvent;

        }

        public async Task<List<Event>> GetAllEventsAsync()
        {
            return await _context.Events.ToListAsync();
        }

        public async Task<bool> RegisterEmployeeAsync(RegisterEmployeeDto dto)
        {
            // Check if event exists
            var eventExists = await _context.Events.AnyAsync(e => e.Id == dto.EventId);
            if (!eventExists)
                throw new ArgumentException("Invalid event ID.");

            // Check if employee exists
            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                throw new ArgumentException("Invalid employee ID.");

            // Check if already registered
            var alreadyRegistered = await _context.EventAttendances
                .AnyAsync(ea => ea.EventId == dto.EventId && ea.EmployeeId == dto.EmployeeId);

            if (alreadyRegistered)
                return false;

            var attendance = new EventAttendance
            {
                EventId = dto.EventId,
                EmployeeId = dto.EmployeeId,
                Attended = false,
                Acknowledged = true
            };

            _context.EventAttendances.Add(attendance);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkEmployeeAttendanceAsync(MarkAttendanceDto dto)
        {
            var eventExists = await _context.Events.AnyAsync(e => e.Id == dto.EventId);
            if (!eventExists)
                throw new ArgumentException("Invalid event ID.");

            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists)
                throw new ArgumentException("Invalid employee ID.");

            var attendance = await _context.EventAttendances
                .FirstOrDefaultAsync(ea => ea.EventId == dto.EventId && ea.EmployeeId == dto.EmployeeId);

            if (attendance == null)
                throw new InvalidOperationException("Employee is not registered for this event.");

            attendance.Attended = true;
            await _context.SaveChangesAsync();
            return true;
        }




    }
}
