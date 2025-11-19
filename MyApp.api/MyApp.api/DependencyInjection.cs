using Microsoft.Extensions.DependencyInjection;
using MyApp.Application;
using MyApp.Infrastructure;
using MyApp.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAppDI(this IServiceCollection services)
        {
            services.AddApplicationDI()
                .AddInfrastrcutureDI()
            .AddSharedDI();
            return services;
        }
    }
}
