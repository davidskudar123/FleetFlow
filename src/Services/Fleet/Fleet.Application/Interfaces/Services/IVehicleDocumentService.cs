using Fleet.Application.DTOs.VehicleDocuments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Interfaces.Services
{
    public interface IVehicleDocumentService
    {
        Task<IReadOnlyList<VehicleDocumentDto>> GetAllAsync(Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default);

        Task<VehicleDocumentDto> GetByIdAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default);

        Task<VehicleDocumentDto> CreateAsync(Guid vehicleId, SaveVehicleDocumentDto dto, Guid companyId, CancellationToken cancellationToken = default);

        Task<VehicleDocumentDto> UpdateAsync(Guid id, Guid vehicleId, SaveVehicleDocumentDto dto, Guid companyId, CancellationToken cancellationToken = default);

        Task DeleteAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<ExpiringDocumentDto>>GetExpiringAsync(ExpiringDocumentQuery parameters, Guid companyId, CancellationToken cancellationToken = default);
    }
}
