using CyberSportTeams.DTO.Create;
using CyberSportTeams.Models;
using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Update
{
    public record UpdatePlayerDTO
    {
        public string Name { get; init; }
        public string Nickname { get; init; }
        public int Salary { get; init; }
        public string Role { get; init; }
        public int? CompositionId { get; init; }
        public IEnumerable<CreatePlayerGameForPlayerDTO>? playerGames { get; init; }
    }
}
