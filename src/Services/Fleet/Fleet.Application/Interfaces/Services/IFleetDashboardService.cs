using Fleet.Application.DTOs.Dashboard;

namespace Fleet.Application.Interfaces.Services;

public interface IFleetDashboardService
{
    Task<FleetDashboardDto> GetStatisticsAsync(Guid companyId, CancellationToken cancellationToken = default);
}