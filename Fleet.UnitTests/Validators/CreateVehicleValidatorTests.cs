using Fleet.Application.DTOs.Vehicles;
using Fleet.Application.Validators.Vehicles;
using Fleet.Domain.Enums;
using FluentValidation.TestHelper;
using Xunit;

namespace Fleet.UnitTests.Validators;

public class CreateVehicleValidatorTests
{
    private readonly CreateVehicleValidator _validator;

    public CreateVehicleValidatorTests()
    {
        _validator = new CreateVehicleValidator();
    }

    [Fact]
    public void Validate_WhenVehicleIsValid_ShouldNotHaveErrors()
    {
        // Arrange
        var dto = CreateValidDto();

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Validate_WhenRegistrationIsEmpty_ShouldHaveError(string? registration)
    {
        var dto = CreateValidDto();

        dto.RegistrationNumber = registration!;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(
            x => x.RegistrationNumber);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("")]
    [InlineData("IIIIIIIIIIIIIIIII")]
    public void Validate_WhenVinIsInvalid_ShouldHaveError(
        string vin)
    {
        var dto = CreateValidDto();

        dto.Vin = vin;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Vin);
    }

    [Fact]
    public void Validate_WhenMileageIsNegative_ShouldHaveError()
    {
        var dto = CreateValidDto();

        dto.Mileage = -100;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Mileage);
    }

    [Fact]
    public void Validate_WhenMileageIsNull_ShouldNotHaveError()
    {
        var dto = CreateValidDto();

        dto.Mileage = null;

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveValidationErrorFor(x => x.Mileage);
    }

    [Theory]
    [InlineData(1800)]
    [InlineData(3000)]
    public void Validate_WhenProductionYearIsInvalid_ShouldHaveError(
        int year)
    {
        var dto = CreateValidDto();

        dto.ProductionYear = year;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(
            x => x.ProductionYear);
    }

    [Fact]
    public void Validate_WhenVehicleTypeIsInvalid_ShouldHaveError()
    {
        var dto = CreateValidDto();

        dto.Type = (VehicleType)99;

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Type);
    }

    private static CreateVehicleDto CreateValidDto()
    {
        return new CreateVehicleDto
        {
            RegistrationNumber = "KR 123 AB",
            Vin = "WMA06XZZ1BW123456",
            Brand = "MAN",
            Model = "TGX 18.440",
            ProductionYear = 2018,
            Mileage = 750000,
            Type = VehicleType.Truck
        };
    }
}