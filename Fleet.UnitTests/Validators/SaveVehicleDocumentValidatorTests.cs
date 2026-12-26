using Fleet.Application.DTOs.VehicleDocuments;
using Fleet.Application.Validators.VehicleDocuments;
using Fleet.Domain.Enums;
using FluentValidation.TestHelper;
using Xunit;

namespace Fleet.UnitTests.Validators;

public class SaveVehicleDocumentValidatorTests
{
    private readonly SaveVehicleDocumentValidator _validator = new();

    [Fact]
    public void Validate_ValidDocument_ShouldNotHaveErrors()
    {
        var dto = CreateValidDocument();

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ExpiryBeforeIssueDate_ShouldHaveError()
    {
        var dto = CreateValidDocument();

        dto.IssueDate = new DateOnly(2026, 12, 1);
        dto.ExpiryDate = new DateOnly(2026, 11, 1);

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(
            x => x.ExpiryDate);
    }

    [Fact]
    public void Validate_MissingExpiryDate_ShouldHaveError()
    {
        var dto = CreateValidDocument();

        dto.ExpiryDate = default;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(
            x => x.ExpiryDate);
    }

    [Fact]
    public void Validate_InvalidDocumentType_ShouldHaveError()
    {
        var dto = CreateValidDocument();

        dto.Type = (VehicleDocumentType)99;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Type);
    }

    [Fact]
    public void Validate_MissingIssueDate_ShouldBeAllowed()
    {
        var dto = CreateValidDocument();

        dto.IssueDate = null;

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ExpiredDocument_ShouldBeAllowed()
    {
        var dto = CreateValidDocument();

        dto.IssueDate = new DateOnly(2024, 1, 1);
        dto.ExpiryDate = new DateOnly(2025, 1, 1);

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    private static SaveVehicleDocumentDto CreateValidDocument()
    {
        return new SaveVehicleDocumentDto
        {
            Type = VehicleDocumentType.Registration,
            DocumentNumber = "REG-001",
            IssueDate = new DateOnly(2026, 1, 1),
            ExpiryDate = new DateOnly(2027, 1, 1),
            Notes = "Test document"
        };
    }
}