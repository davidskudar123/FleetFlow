using Fleet.Application.DTOs.Dashboard;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Interfaces.Services;

namespace Fleet.Application.Services;

public class FleetDashboardService : IFleetDashboardService
{
    private readonly IFleetDashboardRepository _dashboardRepository;

    public FleetDashboardService(IFleetDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public async Task<FleetDashboardDto> GetStatisticsAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _dashboardRepository.GetStatisticsAsync(companyId, today, cancellationToken);
    }
}