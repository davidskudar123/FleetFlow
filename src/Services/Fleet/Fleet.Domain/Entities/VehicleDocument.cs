using Fleet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Domain.Entities
{
    public class VehicleDocument
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid VehicleId { get; set; }

        public VehicleDocumentType Type { get; set; }

        public string? DocumentNumber { get; set; }

        public DateOnly? IssueDate { get; set; }

        public DateOnly ExpiryDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public Vehicle Vehicle { get; set; } = null!;
    }
}
