using Fleet.Application.DTOs.Vehicles;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleet.Application.Validators.Vehicles
{
    public class VehicleQueryValidator : AbstractValidator<VehicleQueryParameters>
    {
        public VehicleQueryValidator()
        {
            RuleFor(x => x.Page)
                .InclusiveBetween(1, 1000000);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100);

            RuleFor(x => x.Search)
                .MaximumLength(100);

            RuleFor(x => x.Brand)
                .MaximumLength(100);

            RuleFor(x => x.Type)
                .IsInEnum()
                .When(x => x.Type.HasValue);

            RuleFor(x => x.Status)
                .IsInEnum()
                .When(x => x.Status.HasValue);

            RuleFor(x => x.ProductionYear)
                .InclusiveBetween(1900, DateTime.UtcNow.Year + 1)
                .When(x => x.ProductionYear.HasValue);

            RuleFor(x => x.SortBy)
                .NotEmpty()
                .Must(sortBy => new[]
                {
                "registrationnumber",
                "brand",
                "model",
                "productionyear",
                "mileage",
                "status",
                "createdat"
                }.Contains(sortBy.ToLowerInvariant()))
                .WithMessage("Invalid sorting property.")
                .When(x => !string.IsNullOrWhiteSpace(x.SortBy));

            RuleFor(x => x.SortBy)
                .NotEmpty();
        }
    }
}
