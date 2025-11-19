using MediatR;
using MyApp.Shared.Shared.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Shared.Shared.Dispatching
{
    public class QueryDispatcher : IQueryDispatcher
    {
        private readonly IMediator _mediator;

        public QueryDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<TResult?> Dispatch<TResult>(IRequest<TResult> query)
        {
            return await _mediator.Send(query);
        }
    }

}
