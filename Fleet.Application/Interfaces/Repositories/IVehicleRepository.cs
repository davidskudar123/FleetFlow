using Fleet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Interfaces.Repositories
{
    public interface IVehicleRepository
    {
        Task<IReadOnlyList<Vehicle>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default);

        Task<Vehicle?> GetByIdAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default);

        Task<bool> RegistrationExistsAsync(string registrationNumber, Guid companyId, Guid? excludedVehicleId = null, CancellationToken cancellationToken = default);

        Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default);

        void Update(Vehicle vehicle);

        void Delete(Vehicle vehicle);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
