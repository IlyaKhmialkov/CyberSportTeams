using CyberSportTeams.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CyberSportTeams.Repository.Configuration
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.HasData
            (
                new Game
                {
                    Id = 1,
                    Name = "CS2",
                    PlaceInTop = 1
                },
                new Game
                {
                    Id = 2,
                    Name = "Dota2",
                    PlaceInTop = 2 
                },
                new Game
                {
                    Id = 3,
                    Name = "PUBG",
                    PlaceInTop = 3
                },
                new Game
                {
                    Id = 4,
                    Name = "Valorant",
                    PlaceInTop = 4
                },
                new Game
                {
                    Id = 5,
                    Name = "Team Fortress 2",
                    PlaceInTop = 5
                }
            );
        }
    }
}
