using Fleet.Application.DTOs.VehicleDocuments;
using Fleet.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.API.Controllers;

[ApiController]
[Route("api/vehicle-documents")]
public class VehicleDocumentAlertsController : ControllerBase
{
    private readonly IVehicleDocumentService _documentService;

    private static readonly Guid CompanyId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public VehicleDocumentAlertsController(IVehicleDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet("expiring")]
    public async Task<ActionResult<IReadOnlyList<ExpiringDocumentDto>>> GetExpiring([FromQuery] ExpiringDocumentQuery parameters, CancellationToken cancellationToken)
    {
        var documents = await _documentService.GetExpiringAsync(parameters, CompanyId, cancellationToken);

        return Ok(documents);
    }
}