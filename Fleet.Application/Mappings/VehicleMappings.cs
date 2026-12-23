using Fleet.Application.DTOs.Vehicles;
using Fleet.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Mappings
{
    public static class VehicleMappings
    {
        public static VehicleDto ToDto(this Vehicle vehicle)
        {
            return new VehicleDto
            {
                Id = vehicle.Id,
                RegistrationNumber = vehicle.RegistrationNumber,
                Vin = vehicle.Vin,
                Brand = vehicle.Brand,
                Model = vehicle.Model,
                ProductionYear = vehicle.ProductionYear,
                Mileage = vehicle.Mileage,
                Type = vehicle.Type,
                Status = vehicle.Status,
                CreatedAt = vehicle.CreatedAt,
                UpdatedAt = vehicle.UpdatedAt
            };
        }

        public static Vehicle ToEntity(this CreateVehicleDto dto, Guid companyId)
        {
            return new Vehicle
            {
                CompanyId = companyId,
                RegistrationNumber = dto.RegistrationNumber.Trim().ToUpperInvariant(),
                Vin = dto.Vin.Trim().ToUpperInvariant(),
                Brand = dto.Brand.Trim(),
                Model = dto.Model.Trim(),
                ProductionYear = dto.ProductionYear,
                Mileage = dto.Mileage,
                Type = dto.Type,
            };
        }

        public static void ApplyUpdate(this Vehicle vehicle, UpdateVehicleDto dto)
        {
            vehicle.RegistrationNumber = dto.RegistrationNumber.Trim().ToUpperInvariant();

            vehicle.Vin = dto.Vin.Trim().ToUpperInvariant();
            vehicle.Brand = dto.Brand.Trim();
            vehicle.Model = dto.Model.Trim();
            vehicle.ProductionYear = dto.ProductionYear;
            vehicle.Mileage = dto.Mileage;
            vehicle.Type = dto.Type;
            vehicle.Status = dto.Status;
            vehicle.UpdatedAt = DateTime.UtcNow;
        }
    }

}
