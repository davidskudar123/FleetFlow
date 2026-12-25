using Fleet.Application.DTOs.Common;
using Fleet.Application.DTOs.Vehicles;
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

        public async Task<PagedResult<Vehicle>> GetAllAsync(VehicleQueryParameters parameters, Guid companyId, CancellationToken cancellationToken = default)
        {
            IQueryable<Vehicle> query = _context.Vehicles.AsNoTracking().Where(v => v.CompanyId == companyId);

            // Search
            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var search = parameters.Search.Trim().ToLowerInvariant();

                query = query.Where(v =>
                    v.RegistrationNumber.ToLower().Contains(search) ||
                    v.Brand.ToLower().Contains(search) ||
                    v.Model.ToLower().Contains(search) ||
                    v.Vin.ToLower().Contains(search));
            }

            // Filter by vehicle type
            if (parameters.Type.HasValue)
            {
                query = query.Where(v => v.Type == parameters.Type.Value);
            }

            // Filter by vehicle status
            if (parameters.Status.HasValue)
            {
                query = query.Where(v => v.Status == parameters.Status.Value);
            }

            // Filter by brand
            if (!string.IsNullOrWhiteSpace(parameters.Brand))
            {
                var brand = parameters.Brand.Trim().ToLowerInvariant();

                query = query.Where(v => v.Brand.ToLower() == brand);
            }

            // Filter by production year
            if (parameters.ProductionYear.HasValue)
            {
                query = query.Where(v => v.ProductionYear == parameters.ProductionYear.Value);
            }

            // Total number of filtered records
            var totalCount = await query.CountAsync(cancellationToken);

            // Sorting
            var orderedQuery = ApplySorting(query, parameters);

            // Pagination
            var vehicles = await orderedQuery
                .Skip((parameters.Page - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<Vehicle>
            {
                Items = vehicles,
                TotalCount = totalCount,
                Page = parameters.Page,
                PageSize = parameters.PageSize
            };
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

        private static IOrderedQueryable<Vehicle> ApplySorting(IQueryable<Vehicle> query, VehicleQueryParameters parameters)
        {
            var descending = parameters.Descending;

            var orderedQuery = parameters.SortBy.ToLowerInvariant() switch
            {
                "brand" => descending
                    ? query.OrderByDescending(v => v.Brand)
                    : query.OrderBy(v => v.Brand),

                "model" => descending
                    ? query.OrderByDescending(v => v.Model)
                    : query.OrderBy(v => v.Model),

                "productionyear" => descending
                    ? query.OrderByDescending(v => v.ProductionYear)
                    : query.OrderBy(v => v.ProductionYear),

                "mileage" => descending
                    ? query.OrderByDescending(v => v.Mileage)
                    : query.OrderBy(v => v.Mileage),

                "status" => descending
                    ? query.OrderByDescending(v => v.Status)
                    : query.OrderBy(v => v.Status),

                "createdat" => descending
                    ? query.OrderByDescending(v => v.CreatedAt)
                    : query.OrderBy(v => v.CreatedAt),

                _ => descending
                    ? query.OrderByDescending(v => v.RegistrationNumber)
                    : query.OrderBy(v => v.RegistrationNumber)
            };

            return orderedQuery.ThenBy(v => v.Id);
        }
    }
}
