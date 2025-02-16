using CyberSportTeams.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CyberSportTeams.Repository.Configuration
{
    public class PlayerGameConfiguration : IEntityTypeConfiguration<PlayerGame>
    {
        public void Configure(EntityTypeBuilder<PlayerGame> builder)
        {
            builder.HasKey(k => new { k.PlayerId, k.GameId });

            builder.HasData
            (
                new PlayerGame
                {
                    PlayerId = 1,
                    GameId = 2,
                    PlayerPlaceInTop = 1,
                },
                new PlayerGame
                {
                    PlayerId = 1,
                    GameId = 1,
                    PlayerPlaceInTop = 4,
                },
                new PlayerGame
                {
                    PlayerId = 2,
                    GameId = 1,
                    PlayerPlaceInTop = 3,
                },
                new PlayerGame
                {
                    PlayerId = 3,
                    GameId = 1,
                    PlayerPlaceInTop = 2,
                },
                new PlayerGame
                {
                    PlayerId = 4,
                    GameId = 1,
                    PlayerPlaceInTop = 1,
                },
                new PlayerGame
                {
                    PlayerId = 5,
                    GameId = 1,
                    PlayerPlaceInTop = 5,
                },
                new PlayerGame
                {
                    PlayerId = 1,
                    GameId = 3,
                    PlayerPlaceInTop = 1,
                },
                new PlayerGame
                {
                    PlayerId = 2,
                    GameId = 2,
                    PlayerPlaceInTop = 3,
                },
                new PlayerGame
                {
                    PlayerId = 4,
                    GameId = 4,
                    PlayerPlaceInTop = 1,
                },
                new PlayerGame
                {
                    PlayerId = 5,
                    GameId = 5,
                    PlayerPlaceInTop = 1,
                },
                new PlayerGame
                {
                    PlayerId = 1,
                    GameId = 4,
                    PlayerPlaceInTop = 4,
                }
            );
        }
    }
}