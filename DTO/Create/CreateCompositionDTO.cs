using CyberSportTeams.Models;
using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Create
{
    public record CreateCompositionDTO
    {
        public int PlaceInTop { get; init; }
    };
}
