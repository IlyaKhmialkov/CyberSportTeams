using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Create
{
    public record CreatePlayerGameForPlayerDTO
    {
        public int PlayerId { get; init; }
        public int GameId { get; init; }
        public int PlayerPlaceInTop { get; init; }
    }
}
