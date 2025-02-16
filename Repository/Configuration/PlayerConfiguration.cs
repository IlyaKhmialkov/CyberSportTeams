using CyberSportTeams.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Data;

namespace CyberSportTeams.Repository.Configuration
{
    public class PlayerConfiguration : IEntityTypeConfiguration<Player>
    {
        public void Configure(EntityTypeBuilder<Player> builder)
        {
            builder.HasData
            (
                new Player
                {
                    Id = 1,
                    Name = "Sanya",
                    Nickname = "Santus",
                    Salary = 1000,
                    CompositionId = 1,
                    Role = "Support"
                },
                new Player
                {
                    Id = 2,
                    Name = "Ilya",
                    Nickname = "Bobick",
                    Salary = 2000,
                    CompositionId = 1,
                    Role = "Open frager"
                },
                new Player
                {
                    Id = 3,
                    Name = "Anton",
                    Nickname = "Antony1337",
                    Salary = 1500,
                    CompositionId = 1,
                    Role = "Bait"
                },
                new Player
                {
                    Id = 4,
                    Name = "Arthur",
                    Nickname = "Art1aan",
                    Salary = 2200,
                    CompositionId = 1,
                    Role = "rush B"
                },
                new Player
                {
                    Id = 5,
                    Name = "idk",
                    Nickname = "1d1k",
                    Salary = 8,
                    CompositionId = 2,
                    Role = "Dinner"
                }
            );
        }
    }
}
