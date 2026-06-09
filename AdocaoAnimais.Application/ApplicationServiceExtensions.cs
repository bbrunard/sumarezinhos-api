using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace AdocaoAnimais.Application
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // MediatR — registra todos os handlers do Assembly de Application
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
    
            // AutoMapper — registra todos os Profiles do Assembly de Application
            services.AddAutoMapper(Assembly.GetExecutingAssembly());
    
            // FluentValidation — registra todos os Validators do Assembly de Application
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
    
            return services;
        }
    }
}