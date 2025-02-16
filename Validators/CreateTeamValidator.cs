using CyberSportTeams.DTO.Create;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class CreateTeamValidator : AbstractValidator<CreateTeamDTO>
    {
        public CreateTeamValidator() {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .Length(1, 50).WithMessage("{PropertyName}'s length shouldn't be more than 50");
        }
    }
}
