using CyberSportTeams.DTO.Create;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class CreatePlayerGameForPlayerValidator : AbstractValidator<CreatePlayerGameForPlayerDTO>
    {
        public CreatePlayerGameForPlayerValidator() {
            RuleFor(x => x.PlayerPlaceInTop)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
            RuleFor(x => x.PlayerId)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
            RuleFor(x => x.GameId)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
        }
    }
}
