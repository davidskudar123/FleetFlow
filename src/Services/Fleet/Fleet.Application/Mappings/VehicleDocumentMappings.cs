using Fleet.Application.DTOs.VehicleDocuments;
using Fleet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Mappings
{
    public static class VehicleDocumentMappings
    {
        public static VehicleDocumentDto ToDto(this VehicleDocument document)
        {
            return new VehicleDocumentDto
            {
                Id = document.Id,
                VehicleId = document.VehicleId,
                Type = document.Type,
                DocumentNumber = document.DocumentNumber,
                IssueDate = document.IssueDate,
                ExpiryDate = document.ExpiryDate,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt
            };
        }

        public static VehicleDocument ToEntity(this SaveVehicleDocumentDto dto, Guid vehicleId)
        {
            return new VehicleDocument
            {
                VehicleId = vehicleId,
                Type = dto.Type,
                DocumentNumber = dto.DocumentNumber?.Trim(),
                IssueDate = dto.IssueDate,
                ExpiryDate = dto.ExpiryDate
            };
        }

        public static void ApplyUpdate(this VehicleDocument document, SaveVehicleDocumentDto dto)
        {
            document.Type = dto.Type;
            document.DocumentNumber = dto.DocumentNumber?.Trim();
            document.IssueDate = dto.IssueDate;
            document.ExpiryDate = dto.ExpiryDate;
            document.UpdatedAt = DateTime.UtcNow;
        }
    }
}
