using Fleet.Application.DTOs.Dashboard;
using Fleet.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.API.Controllers;

[ApiController]
[Route("api/fleet/dashboard")]
public class FleetDashboardController : ControllerBase
{
    private readonly IFleetDashboardService _dashboardService;

    private static readonly Guid CompanyId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public FleetDashboardController(IFleetDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<FleetDashboardDto>> Get(CancellationToken cancellationToken)
    {
        var statistics = await _dashboardService.GetStatisticsAsync(CompanyId, cancellationToken);

        return Ok(statistics);
    }
}