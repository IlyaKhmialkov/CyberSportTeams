using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.Models
{
    public class Game
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int PlaceInTop { get; set; }
        public ICollection<Composition> Compositions { get; } = [];
        public List<Player> Players { get; } = [];
        public List<PlayerGame> PlayerGames { get; } = [];
    }
}
