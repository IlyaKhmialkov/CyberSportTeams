using CyberSportTeams.Models;
using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Update
{
    public record UpdateTeamDTO
    {
        public string Name { get; init; }
    }
}
