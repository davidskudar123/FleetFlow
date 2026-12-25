using Fleet.Application.DTOs.Common;
using Fleet.Application.DTOs.Vehicles;
using Fleet.Application.Exceptions;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Interfaces.Services;
using Fleet.Application.Mappings;
using FluentValidation;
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

        private readonly IValidator<CreateVehicleDto> _createValidator;

        private readonly IValidator<UpdateVehicleDto> _updateValidator;

        private readonly IValidator<VehicleQueryParameters> _queryValidator;

        public VehicleService(IVehicleRepository vehicleRepository, IValidator<CreateVehicleDto> createValidator, IValidator<UpdateVehicleDto> updateValidator, IValidator<VehicleQueryParameters> queryValidator)
        {
            _vehicleRepository = vehicleRepository;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _queryValidator = queryValidator;
        }

        public async Task<PagedResult<VehicleDto>> GetAllAsync(VehicleQueryParameters parameters, Guid companyId, CancellationToken cancellationToken = default)
        {
            await _queryValidator.ValidateAndThrowAsync(parameters, cancellationToken);

            var result = await _vehicleRepository.GetAllAsync(parameters, companyId, cancellationToken);

            return new PagedResult<VehicleDto>
            {
                Items = result.Items
                    .Select(vehicle => vehicle.ToDto())
                    .ToList(),

                TotalCount = result.TotalCount,
                Page = result.Page,
                PageSize = result.PageSize
            };
        }

        public async Task<VehicleDto?> GetByIdAsync(Guid id, Guid companyId, CancellationToken cancellationToken = default)
        {
            var vehicle = await _vehicleRepository
                .GetByIdAsync(id, companyId, cancellationToken);

            return vehicle?.ToDto();
        }

        public async Task<VehicleDto> CreateAsync(CreateVehicleDto dto, Guid companyId, CancellationToken cancellationToken = default)
        {

            await _createValidator.ValidateAndThrowAsync(dto, cancellationToken);

            var registrationNumber = dto.RegistrationNumber.Trim().ToUpperInvariant();

            var exists = await _vehicleRepository
                .RegistrationExistsAsync(
                    registrationNumber,
                    companyId,
                    cancellationToken: cancellationToken);

            if (exists)
            {
                throw new ConflictException("Vehicle with this registration already exists.");
            }

            var vehicle = dto.ToEntity(companyId);

            await _vehicleRepository.AddAsync(vehicle, cancellationToken);

            await _vehicleRepository.SaveChangesAsync(cancellationToken);

            return vehicle.ToDto();
        }

        public async Task<VehicleDto?> UpdateAsync(Guid id, UpdateVehicleDto dto, Guid companyId, CancellationToken cancellationToken = default)
        {
            await _updateValidator.ValidateAndThrowAsync(dto, cancellationToken);

            var vehicle = await _vehicleRepository.GetByIdAsync(id, companyId, cancellationToken);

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
                throw new ConflictException("Vehicle with this registration already exists.");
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
