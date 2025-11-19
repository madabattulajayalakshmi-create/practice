using MyApp.Core.DTOs.Events;
using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    public interface IEventRepository
    {
        Task<EventDetailsDto> GetEventDetailsWithJoinsAsync(int eventId);
        Task<Event> CreateEventAsync(CreateEventDto dto);

        Task<List<Event>> GetAllEventsAsync();

        Task<bool> RegisterEmployeeAsync(RegisterEmployeeDto dto);

        Task<bool> MarkEmployeeAttendanceAsync(MarkAttendanceDto dto);

    }
}
