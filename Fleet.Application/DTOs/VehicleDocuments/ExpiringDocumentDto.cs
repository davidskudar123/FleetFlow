using Fleet.Domain.Enums;

namespace Fleet.Application.DTOs.VehicleDocuments;

public class ExpiringDocumentDto
{
    public Guid DocumentId { get; set; }

    public Guid VehicleId { get; set; }

    public string RegistrationNumber { get; set; } = string.Empty;

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public VehicleDocumentType DocumentType { get; set; }

    public string? DocumentNumber { get; set; }

    public DateOnly ExpiryDate { get; set; }

    public int DaysRemaining { get; set; }

    public DocumentExpiryStatus Status { get; set; }
}