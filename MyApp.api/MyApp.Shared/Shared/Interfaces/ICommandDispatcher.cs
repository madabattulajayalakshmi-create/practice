using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace MyApp.Shared.Shared.Interfaces
{
    public interface ICommandDispatcher
    {
        Task<TResult> Dispatch<TResult>(IRequest<TResult> command);
    }

}
