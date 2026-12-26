using Fleet.Application.DTOs.Dashboard;

namespace Fleet.Application.Interfaces.Repositories;

public interface IFleetDashboardRepository
{
    Task<FleetDashboardDto> GetStatisticsAsync(Guid companyId, DateOnly today, CancellationToken cancellationToken = default);
}