using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.Models
{
    public class PlayerGame
    {
        [Key]
        public int PlayerId { get; set; }
        [Key]
        public int GameId { get; set; }
        public int PlayerPlaceInTop { get; set; }
        public Player Player { get; set; } = null!;
        public Game Game { get; set; } = null!;
    }
}
