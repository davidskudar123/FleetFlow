using Fleet.Application.Interfaces.Repositories;
using Fleet.Infrastructure.Persistence;
using Fleet.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Fleet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<FleetDbContext>(options => options.UseNpgsql(connectionString));

        services.AddScoped<IVehicleRepository, VehicleRepository>();

        services.AddScoped<IVehicleDocumentRepository, VehicleDocumentRepository>();

        services.AddScoped<IFleetDashboardRepository, FleetDashboardRepository>();

        return services;
    }
}