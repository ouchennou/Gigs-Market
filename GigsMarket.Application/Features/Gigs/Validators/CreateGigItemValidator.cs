using FluentValidation;
using GigsMarket.Application.Features.Gigs.Commands;

namespace GigsMarket.Application.Features.Gigs.Validators;
public class CreateGigItemValidator : AbstractValidator<CreateGigItemCommand>
{
    public CreateGigItemValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .Length(3, 100).WithMessage("Title must be between 3 and 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .Length(10, 500).WithMessage("Description must be between 10 and 500 characters");

        RuleFor(x => x.Location)
            .NotEmpty().WithMessage("Location is required");

        RuleFor(x => x.OwnerId)
            .NotEmpty().WithMessage("Owner ID is required");

        RuleFor(x => x.HelpPointsReward)
            .GreaterThan(0).WithMessage("Help points must be greater than 0");
    }
}