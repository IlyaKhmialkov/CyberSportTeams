using CyberSportTeams.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CyberSportTeams.Repository.Configuration
{
    public class CompositionConfiguration : IEntityTypeConfiguration<Composition>
    {
        public void Configure(EntityTypeBuilder<Composition> builder)
        {
            builder.HasData
            (
                new Composition 
                {
                    Id = 1,
                    PlaceInTop = 5,
                    TeamId = 1,
                    GameId = 1
                },
                new Composition
                {
                    Id = 2,
                    PlaceInTop = 4,
                    TeamId = 2,
                    GameId = 1
                },
                new Composition
                {
                    Id = 3,
                    PlaceInTop = 3,
                    TeamId = 3,
                    GameId = 1
                },
                new Composition
                {
                    Id = 4,
                    PlaceInTop = 1,
                    TeamId = 4,
                    GameId = 2
                },
                new Composition
                {
                    Id = 5,
                    PlaceInTop = 2,
                    TeamId = 1,
                    GameId = 3
                }
            );
        }
    }
}
