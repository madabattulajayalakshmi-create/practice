using Microsoft.Extensions.DependencyInjection;

namespace MyApp.Application.Common
{
    public class Dispatcher
    {
        private readonly IServiceProvider _provider;

        public Dispatcher(IServiceProvider provider)
        {
            _provider = provider;
        }

    

        public async Task<TResult> DispatchAsync<TResult>(IQuery<TResult> query)
        {
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));
            dynamic handler = _provider.GetRequiredService(handlerType);
            return await handler.HandleAsync((dynamic)query);
        }
        public async Task<TResult> DispatchAsync<TResult>(ICommand<TResult> command)
        {
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));
            dynamic handler = _provider.GetRequiredService(handlerType);
            return await handler.HandleAsync((dynamic)command);
        }


    }

}
