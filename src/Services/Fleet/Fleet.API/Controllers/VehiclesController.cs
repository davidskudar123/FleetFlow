using Fleet.Application.DTOs.Common;
using Fleet.Application.DTOs.Vehicles;
using Fleet.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fleet.API.Controllers
{
    [ApiController]
    [Route("api/vehicles")]
    public class VehiclesController : ControllerBase
    {
        private readonly IVehicleService _vehicleService;

        // Privremeni CompanyId za lokalno testiranje.
        private static readonly Guid CompanyId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        public VehiclesController(IVehicleService vehicleService)
        {
            _vehicleService = vehicleService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<VehicleDto>>> GetAll([FromQuery] VehicleQueryParameters parameters, CancellationToken cancellationToken)
        {
            var result = await _vehicleService.GetAllAsync(parameters, CompanyId, cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<VehicleDto>> GetById(Guid id, CancellationToken cancellationToken)
        {
            var vehicle = await _vehicleService.GetByIdAsync(id, CompanyId, cancellationToken);

            if (vehicle is null)
            {
                return NotFound();
            }

            return Ok(vehicle);
        }

        [HttpPost]
        public async Task<ActionResult<VehicleDto>> Create([FromBody] CreateVehicleDto dto, CancellationToken cancellationToken)
        {
            var vehicle = await _vehicleService.CreateAsync(dto, CompanyId, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = vehicle.Id },
                vehicle);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<VehicleDto>> Update(Guid id, [FromBody] UpdateVehicleDto dto, CancellationToken cancellationToken)
        {
            var vehicle = await _vehicleService.UpdateAsync(id, dto, CompanyId, cancellationToken);

            if (vehicle is null)
            {
                return NotFound();
            }

            return Ok(vehicle);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _vehicleService.DeleteAsync(id, CompanyId, cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
