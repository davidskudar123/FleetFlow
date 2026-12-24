using Fleet.Application.DTOs.Vehicles;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Interfaces.Services;
using Fleet.Application.Mappings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _vehicleRepository;

        public VehicleService(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }

        public async Task<IReadOnlyList<VehicleDto>> GetAllAsync(Guid companyId, CancellationToken cancellationToken = default)
        {
            var vehicles = await _vehicleRepository.GetAllAsync(companyId, cancellationToken);

            return vehicles
                .Select(vehicle => vehicle.ToDto())
                .ToList();
        }

        public async Task<VehicleDto?> GetByIdAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var vehicle = await _vehicleRepository
                .GetByIdAsync(id, companyId, cancellationToken);

            return vehicle?.ToDto();
        }

        public async Task<VehicleDto> CreateAsync(CreateVehicleDto dto, Guid companyId, CancellationToken cancellationToken = default)
        {
            var registrationNumber = dto.RegistrationNumber.Trim().ToUpperInvariant();

            var exists = await _vehicleRepository
                .RegistrationExistsAsync(
                    registrationNumber,
                    companyId,
                    cancellationToken: cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException("Vehicle with this registration already exists.");
            }

            var vehicle = dto.ToEntity(companyId);

            await _vehicleRepository.AddAsync(vehicle, cancellationToken);

            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return vehicle.ToDto();
        }

        public async Task<VehicleDto?> UpdateAsync(Guid id, UpdateVehicleDto dto, Guid companyId, CancellationToken cancellationToken = default)
        {
            var vehicle = await _vehicleRepository
                .GetByIdAsync(id, companyId, cancellationToken);

            if (vehicle is null)
            {
                return null;
            }

            var registrationNumber = dto.RegistrationNumber.Trim().ToUpperInvariant();

            var exists = await _vehicleRepository
                .RegistrationExistsAsync(
                    registrationNumber,
                    companyId,
                    id,
                    cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException(
                    "Vehicle with this registration already exists.");
            }

            vehicle.ApplyUpdate(dto);

            _vehicleRepository.Update(vehicle);

            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return vehicle.ToDto();
        }

        public async Task<bool> DeleteAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(id, companyId, cancellationToken);

            if (vehicle is null)
            {
                return false;
            }

            _vehicleRepository.Delete(vehicle);

            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
