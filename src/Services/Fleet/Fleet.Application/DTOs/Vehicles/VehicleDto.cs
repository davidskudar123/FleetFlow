using Fleet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.DTOs.Vehicles
{
    public class VehicleDto
    {
        public Guid Id { get; set; }

        public string RegistrationNumber { get; set; } = string.Empty;

        public string Vin { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int ProductionYear { get; set; }

        public int? Mileage { get; set; }

        public VehicleType Type { get; set; }

        public VehicleStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
