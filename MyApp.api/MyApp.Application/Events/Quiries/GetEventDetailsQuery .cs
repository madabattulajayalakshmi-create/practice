using MyApp.Application.Common;
using MyApp.Core.DTOs.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Events.Queiry
{
    public class GetEventDetailsQuery : IQuery<EventDetailsDto>
    {
        public int EventId { get; }

        public GetEventDetailsQuery(int eventId)
        {
            EventId = eventId;
        }
    }

}
