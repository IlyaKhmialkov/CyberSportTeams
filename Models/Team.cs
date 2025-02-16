using System.ComponentModel.DataAnnotations;

namespace CyberSportTeams.Models
{
    public class Team
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public ICollection<Composition> Compositions { get; } = [];
    }
}
