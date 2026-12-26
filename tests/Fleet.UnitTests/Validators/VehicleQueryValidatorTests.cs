using Fleet.Application.DTOs.Vehicles;
using Fleet.Application.Validators.Vehicles;
using FluentValidation.TestHelper;
using Xunit;

namespace Fleet.UnitTests.Validators;

public class VehicleQueryValidatorTests
{
    private readonly VehicleQueryValidator _validator = new();

    [Fact]
    public void Validate_DefaultParameters_ShouldNotHaveErrors()
    {
        var parameters = new VehicleQueryParameters();

        var result = _validator.TestValidate(parameters);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_InvalidPage_ShouldHaveError(int page)
    {
        var parameters = new VehicleQueryParameters
        {
            Page = page
        };

        var result = _validator.TestValidate(parameters);

        result.ShouldHaveValidationErrorFor(x => x.Page);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(500)]
    public void Validate_InvalidPageSize_ShouldHaveError(int pageSize)
    {
        var parameters = new VehicleQueryParameters
        {
            PageSize = pageSize
        };

        var result = _validator.TestValidate(parameters);

        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Theory]
    [InlineData("brand")]
    [InlineData("mileage")]
    [InlineData("registrationNumber")]
    [InlineData("BRAND")]
    public void Validate_ValidSortBy_ShouldNotHaveError(string sortBy)
    {
        var parameters = new VehicleQueryParameters
        {
            SortBy = sortBy
        };

        var result = _validator.TestValidate(parameters);

        result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_InvalidSortBy_ShouldHaveError()
    {
        var parameters = new VehicleQueryParameters
        {
            SortBy = "unknown"
        };

        var result = _validator.TestValidate(parameters);

        result.ShouldHaveValidationErrorFor(x => x.SortBy);
    }
}