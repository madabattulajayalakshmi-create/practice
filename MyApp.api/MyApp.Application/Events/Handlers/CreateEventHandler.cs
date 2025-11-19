using MyApp.Application.Common;
using MyApp.Application.Events.commands;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.Handlers
{
    public class CreateEventHandler : ICommandHandler<CreateEventCommand, Event>
    {
        private readonly IEventRepository _eventRepository;

        public CreateEventHandler(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<Event> HandleAsync(CreateEventCommand command)
        {
            var createdEvent = await _eventRepository.CreateEventAsync(command.Event);
            return createdEvent;
        }
    }

}
