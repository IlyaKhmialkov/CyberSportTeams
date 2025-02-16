using CyberSportTeams.Models;
using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.DTO.Create
{
    public record CreatePlayerDTO
    {
        public string Name { get; init; }
        public string Nickname { get; init; }
        public int Salary { get; init; }
        public string Role { get; init; }
    }
}
