using MyApp.Application.Common;
using MyApp.Application.Events.Quiries;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.Handlers
{
    public class GetAllEventsHandler : IQueryHandler<GetAllEventsQuery, List<Event>>
    {
        private readonly IEventRepository _eventRepository;

        public GetAllEventsHandler(IEventRepository eventRepository)
        {
            _eventRepository = eventRepository;
        }

        public async Task<List<Event>> HandleAsync(GetAllEventsQuery query)
        {
            return await _eventRepository.GetAllEventsAsync();
        }
    }

}
