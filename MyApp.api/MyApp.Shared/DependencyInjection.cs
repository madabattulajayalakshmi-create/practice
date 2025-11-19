using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Shared.Shared.Dispatching;
using MyApp.Shared.Shared.Interfaces;

namespace MyApp.Shared
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddSharedDI(this IServiceCollection services)
        {
            services.AddScoped<ICommandDispatcher, CommandDispatcher>();
           services.AddScoped<IQueryDispatcher, QueryDispatcher>();
            return services;
        }

    }
}
