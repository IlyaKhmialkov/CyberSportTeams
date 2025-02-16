using CyberSportTeams.DTO.Update;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class UpdateCompositionValidator : AbstractValidator<UpdateCompositionDTO>
    {
        public UpdateCompositionValidator() {
            RuleFor(x => x.PlaceInTop)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
            RuleFor(x => x.TeamId)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
            RuleFor(x => x.GameId)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
        }
    }
}