using Fleet.Application.DTOs.Dashboard;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Domain.Enums;
using Fleet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Fleet.Infrastructure.Repositories;

public class FleetDashboardRepository : IFleetDashboardRepository
{
    private readonly FleetDbContext _context;

    public FleetDashboardRepository(FleetDbContext context)
    {
        _context = context;
    }

    public async Task<FleetDashboardDto> GetStatisticsAsync(Guid companyId, DateOnly today, CancellationToken cancellationToken = default)
    {
        var next7Days = today.AddDays(7);
        var next15Days = today.AddDays(15);
        var next30Days = today.AddDays(30);

        var vehicleStatistics = await _context.Vehicles
            .AsNoTracking()
            .Where(v => v.CompanyId == companyId)
            .GroupBy(v => 1)
            .Select(g => new FleetDashboardDto
            {
                TotalVehicles = g.Count(),

                AvailableVehicles = g.Count(v =>
                    v.Status == VehicleStatus.Available),

                VehiclesInTransport = g.Count(v =>
                    v.Status == VehicleStatus.InTransport),

                VehiclesInMaintenance = g.Count(v =>
                    v.Status == VehicleStatus.InService),

                InactiveVehicles = g.Count(v =>
                    v.Status == VehicleStatus.Inactive),

                TotalTrucks = g.Count(v =>
                    v.Type == VehicleType.Truck),

                TotalTrailers = g.Count(v =>
                    v.Type == VehicleType.Trailer ||
                    v.Type == VehicleType.SemiTrailer)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? new FleetDashboardDto();

        var documentStatistics =
            await _context.VehicleDocuments
                .AsNoTracking()
                .Where(d =>
                    d.Vehicle.CompanyId == companyId)
                .GroupBy(d => 1)
                .Select(g => new
                {
                    Total = g.Count(),

                    Expired = g.Count(d =>
                        d.ExpiryDate < today),

                    Within7Days = g.Count(d =>
                        d.ExpiryDate >= today &&
                        d.ExpiryDate <= next7Days),

                    Within15Days = g.Count(d =>
                        d.ExpiryDate >= today &&
                        d.ExpiryDate <= next15Days),

                    Within30Days = g.Count(d =>
                        d.ExpiryDate >= today &&
                        d.ExpiryDate <= next30Days)
                })
                .FirstOrDefaultAsync(cancellationToken);

        vehicleStatistics.TotalDocuments = documentStatistics?.Total ?? 0;

        vehicleStatistics.ExpiredDocuments = documentStatistics?.Expired ?? 0;

        vehicleStatistics.ExpiringWithin7Days = documentStatistics?.Within7Days ?? 0;

        vehicleStatistics.ExpiringWithin15Days = documentStatistics?.Within15Days ?? 0;

        vehicleStatistics.ExpiringWithin30Days = documentStatistics?.Within30Days ?? 0;

        return vehicleStatistics;
    }
}