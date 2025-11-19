using MyApp.Application.Common;
using MyApp.Application.Events.commands;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.Handlers
{
    public class MarkAttendanceHandler : ICommandHandler<MarkAttendanceCommand, bool>
    {
        private readonly IEventRepository _eventRepository;

        public MarkAttendanceHandler(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<bool> HandleAsync(MarkAttendanceCommand command)
        {
            return await _eventRepository.MarkEmployeeAttendanceAsync(command.Attendance);
        }
    }

}
