using Fleet.Application.DTOs.VehicleDocuments;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Validators.VehicleDocuments
{
    public class SaveVehicleDocumentValidator : AbstractValidator<SaveVehicleDocumentDto>
    {
        public SaveVehicleDocumentValidator()
        {
            RuleFor(x => x.Type)
                .IsInEnum();

            RuleFor(x => x.DocumentNumber)
                .MaximumLength(100);

            RuleFor(x => x.ExpiryDate)
                .NotEmpty()
                .WithMessage("Expiry date is required.");

            RuleFor(x => x.IssueDate)
                .Must(date => !date.HasValue ||
                              date.Value != DateOnly.MinValue)
                .WithMessage("Invalid issue date.");

            RuleFor(x => x.ExpiryDate)
                .Must((dto, expiryDate) =>
                    !dto.IssueDate.HasValue ||
                    expiryDate >= dto.IssueDate.Value)
                .WithMessage(
                    "Expiry date cannot be before issue date.");

            RuleFor(x => x.Notes)
                .MaximumLength(1000);
        }
    }
}
