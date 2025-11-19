using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Shared.Shared.Interfaces
{
    public interface IQueryDispatcher
    {
        Task<TResult?> Dispatch<TResult>(IRequest<TResult> query);
    }

}
