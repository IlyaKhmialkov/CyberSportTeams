using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.Models
{
    public class Composition
    {
        [Key]
        public int Id { get; set; }
        public int PlaceInTop { get; set; }

        [Required]
        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

        [Required]
        public int GameId { get; set; }
        public Game Game { get; set; } = null!;
        public ICollection<Player> Players { get; } = [];
    }
}
