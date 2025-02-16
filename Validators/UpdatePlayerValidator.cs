using CyberSportTeams.DTO.Create;
using CyberSportTeams.DTO.Update;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class UpdatePlayerValidator : AbstractValidator<UpdatePlayerDTO>
    {
        public UpdatePlayerValidator() {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .Length(1, 50).WithMessage("{PropertyName}'s length shouldn't be more than 50");
            RuleFor(x => x.Nickname)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .Length(1, 50).WithMessage("{PropertyName}'s length shouldn't be more than 50");
            RuleFor(x => x.Salary)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .Length(1, 100).WithMessage("{PropertyName}'s length shouldn't be more than 100");
            RuleFor(x => x.CompositionId)
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0");
            RuleForEach(x => x.playerGames).SetValidator(new CreatePlayerGameForPlayerValidator());
        }
    }
}