using Fleet.Application.DTOs.Vehicles;
using FluentValidation;

namespace Fleet.Application.Validators.Vehicles;

public class UpdateVehicleValidator
    : AbstractValidator<UpdateVehicleDto>
{
    public UpdateVehicleValidator()
    {
        RuleFor(x => x.RegistrationNumber)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Vin)
            .NotEmpty()
            .Length(17)
            .Matches("^[A-HJ-NPR-Z0-9]{17}$")
            .WithMessage("VIN must contain 17 valid characters.");

        RuleFor(x => x.Brand)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Model)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.ProductionYear)
            .InclusiveBetween(1900, DateTime.UtcNow.Year + 1);

        RuleFor(x => x.Mileage)
            .GreaterThanOrEqualTo(0)
            .When(x => x.Mileage.HasValue);

        RuleFor(x => x.Type)
            .IsInEnum();

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}