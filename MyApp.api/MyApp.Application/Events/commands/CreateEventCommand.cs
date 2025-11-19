using MyApp.Application.Common;
using MyApp.Core.DTOs.Events;
using MyApp.Core.Entities;

namespace MyApp.Application.Events.commands
{
    public class CreateEventCommand : ICommand<Event>
    {
        public CreateEventDto Event { get; }

        public CreateEventCommand(CreateEventDto eventDto)
        {
            Event = eventDto;
        }
    }

}
