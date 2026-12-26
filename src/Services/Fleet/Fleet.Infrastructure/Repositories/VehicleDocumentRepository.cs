using Fleet.Application.Interfaces.Repositories;
using Fleet.Domain.Entities;
using Fleet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Infrastructure.Repositories
{
    public class VehicleDocumentRepository : IVehicleDocumentRepository
    {
        private readonly FleetDbContext _context;

        public VehicleDocumentRepository(FleetDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<VehicleDocument>> GetAllAsync(Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.VehicleDocuments
                .AsNoTracking()
                .Where(d =>
                    d.VehicleId == vehicleId &&
                    d.Vehicle.CompanyId == companyId)
                .OrderBy(d => d.ExpiryDate)
                .ThenBy(d => d.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<VehicleDocument?> GetByIdAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default)
        {
            return await _context.VehicleDocuments.FirstOrDefaultAsync(d =>
                    d.Id == id &&
                    d.VehicleId == vehicleId &&
                    d.Vehicle.CompanyId == companyId,
                    cancellationToken);
        }

        public async Task AddAsync(VehicleDocument document, CancellationToken cancellationToken = default)
        {
            await _context.VehicleDocuments.AddAsync(
                document, cancellationToken);
        }

        public void Delete(VehicleDocument document)
        {
            _context.VehicleDocuments.Remove(document);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(
                cancellationToken);
        }

        public async Task<IReadOnlyList<VehicleDocument>> GetExpiringAsync(Guid companyId, DateOnly today, DateOnly until, bool includeExpired, CancellationToken cancellationToken = default)
        {
            IQueryable<VehicleDocument> query =
                _context.VehicleDocuments
                    .AsNoTracking()
                    .Include(d => d.Vehicle)
                    .Where(d =>
                        d.Vehicle.CompanyId == companyId &&
                        d.ExpiryDate <= until);

            if (!includeExpired)
            {
                query = query.Where(d =>
                    d.ExpiryDate >= today);
            }

            return await query.OrderBy(d => d.ExpiryDate).ThenBy(d => d.Id).ToListAsync(cancellationToken);
        }
    }
}
