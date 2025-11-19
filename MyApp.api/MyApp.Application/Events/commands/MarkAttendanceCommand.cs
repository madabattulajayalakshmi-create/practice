using MyApp.Application.Common;
using MyApp.Core.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.commands
{
    public class MarkAttendanceCommand : ICommand<bool>
    {
        public MarkAttendanceDto Attendance { get; }

        public MarkAttendanceCommand(MarkAttendanceDto dto)
        {
            Attendance = dto;
        }
    }

}
