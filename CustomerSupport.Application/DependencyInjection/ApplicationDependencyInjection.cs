using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CustomerSupport.Application.Interfaces;
using CustomerSupport.Application.Mappings;
using CustomerSupport.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerSupport.Application.DependencyInjection
{
    public static class ApplicationDependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(cgf => {
                cgf.AddProfile(new MappingProfile());
            });
            services.AddScoped<ITicketService, TicketService>();
            return services;
        }
    }
}
