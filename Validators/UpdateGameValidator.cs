using CyberSportTeams.DTO.Update;
using FluentValidation;

namespace CyberSportTeams.Validators
{
    public class UpdateGameValidator : AbstractValidator<UpdateGameDTO>
    {
        public UpdateGameValidator() {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .Length(1, 50).WithMessage("{PropertyName}'s length shouldn't be more than 50"); 
            RuleFor(x => x.PlaceInTop)
                .NotEmpty().WithMessage("{PropertyName} shouldn't be empty")
                .GreaterThan(0).WithMessage("{PropertyName} shouldn't be less than 0"); 
        }    
    }
}
