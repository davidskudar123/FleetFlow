using Fleet.Application.DTOs.Common;
using Fleet.Application.DTOs.Vehicles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Interfaces.Services
{
    public interface IVehicleService
    {
        Task<PagedResult<VehicleDto>> GetAllAsync(VehicleQueryParameters parameters, Guid companyId, CancellationToken cancellationToken = default);
        Task<VehicleDto?> GetByIdAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default);

        Task<VehicleDto> CreateAsync(CreateVehicleDto dto, Guid companyId, CancellationToken cancellationToken = default);

        Task<VehicleDto?> UpdateAsync( Guid id, UpdateVehicleDto dto, Guid companyId, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default);

    }
}
