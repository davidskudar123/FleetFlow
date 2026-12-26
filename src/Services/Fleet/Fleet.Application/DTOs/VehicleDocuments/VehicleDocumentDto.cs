using Fleet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.DTOs.VehicleDocuments
{
    public class VehicleDocumentDto
    {
        public Guid Id { get; set; }

        public Guid VehicleId { get; set; }

        public VehicleDocumentType Type { get; set; }

        public string? DocumentNumber { get; set; }

        public DateOnly? IssueDate { get; set; }

        public DateOnly ExpiryDate { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
