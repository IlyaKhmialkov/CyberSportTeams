using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.Models
{
    public class Player
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Nickname { get; set; }
        public int Salary { get; set; } = 0;
        public int? CompositionId { get; set; }
        public Composition Composition { get; set; } = null!;
        public string Role { get; set; }
        public List<Game> Games { get; } = [];
        public List<PlayerGame> PlayerGames { get; } = [];
    }
}
