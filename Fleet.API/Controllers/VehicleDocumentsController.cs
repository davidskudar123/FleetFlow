using Fleet.Application.DTOs.VehicleDocuments;
using Fleet.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.API.Controllers;

[ApiController]
[Route("api/vehicles/{vehicleId:guid}/documents")]
public class VehicleDocumentsController : ControllerBase
{
    private readonly IVehicleDocumentService _documentService;

    // Privremeno, dok ne implementiramo Identity Service.
    private static readonly Guid CompanyId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public VehicleDocumentsController(IVehicleDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VehicleDocumentDto>>> GetAll(Guid vehicleId, CancellationToken cancellationToken)
    {
        var documents = await _documentService.GetAllAsync(vehicleId, CompanyId, cancellationToken);

        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleDocumentDto>> GetById(Guid vehicleId, Guid id, CancellationToken cancellationToken)
    {
        var document = await _documentService.GetByIdAsync(id, vehicleId, CompanyId, cancellationToken);

        return Ok(document);
    }

    [HttpPost]
    public async Task<ActionResult<VehicleDocumentDto>> Create(Guid vehicleId, [FromBody] SaveVehicleDocumentDto dto, CancellationToken cancellationToken)
    {
        var document = await _documentService.CreateAsync(vehicleId, dto, CompanyId, cancellationToken);

        return CreatedAtAction(nameof(GetById), 
            new
            {
                vehicleId,
                id = document.Id
            },
            document);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VehicleDocumentDto>> Update(Guid vehicleId, Guid id, [FromBody] SaveVehicleDocumentDto dto, CancellationToken cancellationToken)
    {
        var document = await _documentService.UpdateAsync(id, vehicleId, dto, CompanyId, cancellationToken);

        return Ok(document);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid vehicleId, Guid id, CancellationToken cancellationToken)
    {
        await _documentService.DeleteAsync(id, vehicleId, CompanyId, cancellationToken);

        return NoContent();
    }
}