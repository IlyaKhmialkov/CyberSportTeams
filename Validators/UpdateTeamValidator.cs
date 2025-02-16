using CyberSportTeams.DTO.Update;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class UpdateTeamValidator : AbstractValidator<UpdateTeamDTO>
    {
        public UpdateTeamValidator() { 
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .Length(1, 50).WithMessage("{PropertyName}'s length shouldn't be more than 50");
        }
    }
}
