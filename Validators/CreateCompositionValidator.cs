using CyberSportTeams.DTO.Create;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class CreateCompositionValidator : AbstractValidator<CreateCompositionDTO>
    {
        public CreateCompositionValidator() {
            RuleFor(x => x.PlaceInTop)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
        }
    }
}
