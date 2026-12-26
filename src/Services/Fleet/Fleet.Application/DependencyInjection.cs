using Fleet.Application.Interfaces.Services;
using Fleet.Application.Services;
using Fleet.Application.Validators.Vehicles;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Fleet.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IVehicleService, VehicleService>();

        services.AddScoped<IVehicleDocumentService, VehicleDocumentService>();

        services.AddValidatorsFromAssemblyContaining<CreateVehicleValidator>();

        services.AddScoped<IFleetDashboardService, FleetDashboardService>();

        return services;
    }
}