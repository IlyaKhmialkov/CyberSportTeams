using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Create
{
    public record CreateGameDTO
    {
        public string Name { get; init; }
        public int PlaceInTop { get; init; }
    }
}
