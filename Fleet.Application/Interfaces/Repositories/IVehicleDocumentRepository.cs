using Fleet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Interfaces.Repositories
{
    public interface IVehicleDocumentRepository
    {
        Task<IReadOnlyList<VehicleDocument>> GetAllAsync(Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default);

        Task<VehicleDocument?> GetByIdAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default);

        Task AddAsync(VehicleDocument document, CancellationToken cancellationToken = default);

        void Delete(VehicleDocument document);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<VehicleDocument>> GetExpiringAsync(Guid companyId, DateOnly today, DateOnly until, bool includeExpired, CancellationToken cancellationToken = default);
    }
}
