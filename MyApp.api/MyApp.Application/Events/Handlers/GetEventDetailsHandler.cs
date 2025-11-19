using MyApp.Application.Common;
using MyApp.Application.Events.Queiry;
using MyApp.Core.DTOs.Events;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.QueryHandlers
{
    public class GetEventDetailsHandler : IQueryHandler<GetEventDetailsQuery, EventDetailsDto>
    {
        private readonly IEventRepository _eventRepository;

        public GetEventDetailsHandler(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<EventDetailsDto> HandleAsync(GetEventDetailsQuery query)
        {
            return await _eventRepository.GetEventDetailsWithJoinsAsync(query.EventId);
        }
    }

}
