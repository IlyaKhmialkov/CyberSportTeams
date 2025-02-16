using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Create
{
    public record CreatePlayerGameDTO
    {
        public int PlayerPlaceInTop { get; init; }
    }
}
