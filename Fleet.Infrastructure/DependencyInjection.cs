using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Interfaces.Services;
using Fleet.Application.Services;
using Fleet.Application.Validators.Vehicles;
using Fleet.Infrastructure.Persistence;
using Fleet.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<FleetDbContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<IVehicleRepository,
                VehicleRepository>();

            return services;
        }
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IVehicleService, VehicleService>();

            services.AddValidatorsFromAssemblyContaining<CreateVehicleValidator>();

            return services;
        }
    }
}
