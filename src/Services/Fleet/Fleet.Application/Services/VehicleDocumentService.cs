using Fleet.Application.Common;
using Fleet.Application.DTOs.VehicleDocuments;
using Fleet.Application.Exceptions;
using Fleet.Application.Interfaces.Repositories;
using Fleet.Application.Interfaces.Services;
using Fleet.Application.Mappings;
using Fleet.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Services
{
    public class VehicleDocumentService : IVehicleDocumentService
    {
        private readonly IVehicleDocumentRepository _documentRepository;

        private readonly IVehicleRepository _vehicleRepository;

        private readonly IValidator<SaveVehicleDocumentDto> _validator;

        private readonly IValidator<ExpiringDocumentQuery> _expiryQueryValidator;

        public VehicleDocumentService(IVehicleDocumentRepository documentRepository, IVehicleRepository vehicleRepository, IValidator<SaveVehicleDocumentDto> validator, IValidator<ExpiringDocumentQuery> expiryQueryValidator)
        {
            _documentRepository = documentRepository;
            _vehicleRepository = vehicleRepository;
            _validator = validator;
            _expiryQueryValidator = expiryQueryValidator;
        }

        public async Task<IReadOnlyList<VehicleDocumentDto>> GetAllAsync(Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default)
        {
            await EnsureVehicleExistsAsync(vehicleId, companyId, cancellationToken);

            var documents = await _documentRepository.GetAllAsync(vehicleId, companyId, cancellationToken);

            return documents.Select(document => document.ToDto()).ToList();
        }

        public async Task<VehicleDocumentDto> GetByIdAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var document = await GetDocumentOrThrowAsync(id, vehicleId, companyId, cancellationToken);

            return document.ToDto();
        }

        public async Task<VehicleDocumentDto> CreateAsync(Guid vehicleId, SaveVehicleDocumentDto dto, Guid companyId, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(dto, cancellationToken);

            await EnsureVehicleExistsAsync(vehicleId, companyId, cancellationToken);

            var document = dto.ToEntity(vehicleId);

            await _documentRepository.AddAsync(document, cancellationToken);

            await _documentRepository.SaveChangesAsync(cancellationToken);

            return document.ToDto();
        }

        public async Task<VehicleDocumentDto> UpdateAsync(Guid id, Guid vehicleId, SaveVehicleDocumentDto dto, Guid companyId, CancellationToken cancellationToken = default)
        {
            await _validator.ValidateAndThrowAsync(dto, cancellationToken);

            var document = await GetDocumentOrThrowAsync(id, vehicleId, companyId, cancellationToken);

            document.ApplyUpdate(dto);

            await _documentRepository.SaveChangesAsync(cancellationToken);

            return document.ToDto();
        }

        public async Task DeleteAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var document = await GetDocumentOrThrowAsync(id, vehicleId, companyId, cancellationToken);

            _documentRepository.Delete(document);

            await _documentRepository.SaveChangesAsync(cancellationToken);
        }

        private async Task EnsureVehicleExistsAsync(Guid vehicleId, Guid companyId, CancellationToken cancellationToken)
        {
            var vehicle = await _vehicleRepository.GetByIdAsync(vehicleId, companyId, cancellationToken);

            if (vehicle is null)
            {
                throw new NotFoundException($"Vehicle with ID {vehicleId} was not found.");
            }
        }

        private async Task<VehicleDocument> GetDocumentOrThrowAsync(Guid id, Guid vehicleId, Guid companyId, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdAsync(id, vehicleId, companyId, cancellationToken);

            if (document is null)
            {
                throw new NotFoundException($"Document with ID {id} was not found.");
            }

            return document;
        }

        public async Task<IReadOnlyList<ExpiringDocumentDto>> GetExpiringAsync(ExpiringDocumentQuery parameters, Guid companyId, CancellationToken cancellationToken = default)
        {
            await _expiryQueryValidator.ValidateAndThrowAsync(parameters, cancellationToken);

            var today = DateOnly.FromDateTime(DateTime.Today);

            var until = today.AddDays(parameters.Days);

            var documents = await _documentRepository.GetExpiringAsync(
                    companyId,
                    today,
                    until,
                    parameters.IncludeExpired,
                    cancellationToken);

            return documents.Select(document =>
            {
                var daysRemaining =
                    DocumentExpiryCalculator.CalculateDaysRemaining(
                        document.ExpiryDate, today);

                return new ExpiringDocumentDto
                {
                    DocumentId = document.Id,
                    VehicleId = document.VehicleId,

                    RegistrationNumber =
                        document.Vehicle.RegistrationNumber,

                    Brand = document.Vehicle.Brand,
                    Model = document.Vehicle.Model,

                    DocumentType = document.Type,
                    DocumentNumber = document.DocumentNumber,

                    ExpiryDate = document.ExpiryDate,

                    DaysRemaining = daysRemaining,

                    Status = DocumentExpiryCalculator.GetStatus(daysRemaining)
                };
            }).ToList();
        }
    }
}
