using CyberSportTeams.Models;
using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Update
{
    public record UpdateCompositionDTO
    {
        public int PlaceInTop { get; init; }
        public int TeamId { get; init; }
        public int GameId { get; init; }
    };
}
