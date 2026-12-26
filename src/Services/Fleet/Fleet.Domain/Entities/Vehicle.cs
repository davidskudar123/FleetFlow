using Fleet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Domain.Entities
{
    public class Vehicle
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CompanyId { get; set; }

        public string RegistrationNumber { get; set; } = string.Empty;

        public string Vin { get; set; } = string.Empty;

        public string Brand { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int ProductionYear { get; set; }

        public int? Mileage { get; set; }

        public VehicleType Type { get; set; }

        public VehicleStatus Status { get; set; } = VehicleStatus.Available;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public ICollection<VehicleDocument> Documents { get; set; } = new List<VehicleDocument>();
    }
}
