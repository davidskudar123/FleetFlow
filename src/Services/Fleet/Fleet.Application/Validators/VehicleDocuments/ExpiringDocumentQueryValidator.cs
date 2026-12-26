using Fleet.Application.DTOs.VehicleDocuments;
using FluentValidation;

namespace Fleet.Application.Validators.VehicleDocuments;

public class ExpiringDocumentQueryValidator : AbstractValidator<ExpiringDocumentQuery>
{
    public ExpiringDocumentQueryValidator()
    {
        RuleFor(x => x.Days)
            .InclusiveBetween(0, 365);
    }
}