using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Create
{
    public record CreateTeamDTO
    {
        public string Name { get; init; }
    }
}
