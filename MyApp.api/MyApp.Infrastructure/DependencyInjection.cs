using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Common;
using MyApp.Application.Employees.Commands;
using MyApp.Application.Employees.Handlers;
using MyApp.Application.Events.commands;
using MyApp.Application.Events.Handlers;
using MyApp.Application.Events.Queiry;
using MyApp.Application.Events.QueryHandlers;
using MyApp.Application.Events.Quiries;
using MyApp.Core.DTOs.Events;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using MyApp.Infrastructure.Data;
using MyApp.Infrastructure.Repositories;

namespace MyApp.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastrcutureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Server=192.168.29.168;Database=master;User Id=sa;Password=Appleipod@123;TrustServerCertificate=True;MultipleActiveResultSets=true");
            }
            );

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeLeaveRepository, EmployeeLeaveRepository>();
            services.AddScoped<IEventRepository, EventRepository>();

            services.AddScoped<Dispatcher>();

            services.AddScoped<ICommandHandler<AddEmployeeCommand, Employee>, AddEmployeeCommandHandler>();
            services.AddScoped<ICommandHandler<DeleteEmployeeCommand, bool>, DeleteEmployeeHandler>();
            services.AddScoped<IQueryHandler<GetEventDetailsQuery, EventDetailsDto>, GetEventDetailsHandler>();
            services.AddScoped<ICommandHandler<CreateEventCommand, Event>, CreateEventHandler>();
            services.AddScoped<IQueryHandler<GetAllEventsQuery, List<Event>>, GetAllEventsHandler>();
            services.AddScoped<ICommandHandler<RegisterEmployeeCommand, bool>, RegisterEmployeeHandler>();
            services.AddScoped<ICommandHandler<MarkAttendanceCommand, bool>, MarkAttendanceHandler>();
            return services;
        }
    }
}
