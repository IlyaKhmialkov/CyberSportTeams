using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Update
{
    public record UpdateGameDTO
    {
        public string Name { get; init; }
        public int PlaceInTop { get; init; }
    }
}
