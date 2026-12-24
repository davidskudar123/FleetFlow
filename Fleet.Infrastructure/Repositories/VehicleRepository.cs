using Fleet.Application.Exceptions;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Domain.Entities;
using Fleet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly FleetDbContext _context;

        public VehicleRepository(FleetDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Vehicle>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.Vehicles
                .AsNoTracking()
                .Where(v => v.CompanyId == companyId)
                .OrderBy(v => v.RegistrationNumber)
                .ToListAsync(cancellationToken);
        }

        public async Task<Vehicle?> GetByIdAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.Vehicles
                .FirstOrDefaultAsync(
                    v => v.Id == id &&
                         v.CompanyId == companyId,
                    cancellationToken);
        }

        public async Task<bool> RegistrationExistsAsync(string registrationNumber, Guid companyId, Guid? excludedVehicleId = null, CancellationToken cancellationToken = default)
        {
            return await _context.Vehicles
                .AnyAsync(v =>
                    v.CompanyId == companyId &&
                    v.RegistrationNumber == registrationNumber &&
                    (!excludedVehicleId.HasValue ||
                     v.Id != excludedVehicleId.Value),
                    cancellationToken);
        }

        public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
        {
            await _context.Vehicles.AddAsync(vehicle, cancellationToken);
        }

        public void Update(Vehicle vehicle)
        {
            // Vehicle je već praćen kroz DbContext jer je
            // dohvaćen pomoću GetByIdAsync.
            // EF Core automatski detektira promjene.
        }

        public void Delete(Vehicle vehicle)
        {
            _context.Vehicles.Remove(vehicle);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException pg
                      && pg.SqlState == PostgresErrorCodes.UniqueViolation
                      && pg.ConstraintName ==
                          "IX_Vehicles_CompanyId_RegistrationNumber")
            {
                throw new ConflictException("Vehicle with this registration already exists.", ex);
            }
        }
    }
}
