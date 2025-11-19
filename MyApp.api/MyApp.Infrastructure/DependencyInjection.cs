using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Application.Common;
using MyApp.Application.Companies.Commands;
using MyApp.Application.Companies.Handlers;
using MyApp.Application.Companies.Queries;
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
                options.UseSqlServer("Server=;Database=master;User Id=sa;Password=Appleipod@123;TrustServerCertificate=True;MultipleActiveResultSets=true");
            }
            );

            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IEmployeeLeaveRepository, EmployeeLeaveRepository>();
            services.AddScoped<IEmailRepository, EmailRepository>();
            services.AddScoped<ISampleRepository, SampleRepository>();

            services.AddScoped<Dispatcher>();

            services.AddScoped<ICommandHandler<DeleteCompanyCommand>, DeleteCompanyHandler>();
            services.AddScoped<ICommandHandler<UpdateCompanyCommand>, UpdateCompanyHandler>();
            services.AddScoped<IQueryHandler<GetAllManagersQuery, IEnumerable<Manager>>, GetAllManagersHandler>();
            services.AddScoped<ICommandHandler<CreateCompanyCommand>, CreateCompanyHandler>();
            services.AddScoped<IQueryHandler<GetCompanyByIdQuery, Company?>, GetCompanyByIdHandler>();
            services.AddScoped<IQueryHandler<GetAllCompanyQuery, IEnumerable<Company>>, GetAllCompanyHandler>();
            services.AddScoped<ICommandHandler<CreateCompanyWithManagerCommand>, CreateCompanyWithManagerHandler>();
            services.AddScoped<ICommandHandler<CreateManagerCommand>, CreateManagerHandler>();
            services.AddScoped<ICommandHandler<PatchCompanyCommand>, PatchCompanyHandler>();

            return services;
        }
    }
}
