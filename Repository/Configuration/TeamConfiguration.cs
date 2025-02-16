using CyberSportTeams.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CyberSportTeams.Repository.Configuration
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            builder.HasData
            (
                new Team
                {
                    Id = 1,
                    Name = "Team 1"
                },
                new Team
                {
                    Id = 2,
                    Name = "Team 2"
                },
                new Team
                {
                    Id = 3,
                    Name = "Team 3"
                },
                new Team
                {
                    Id = 4,
                    Name = "Team 4"
                },
                new Team
                {
                    Id = 5,
                    Name = "Team 5"
                }
            );
        }
    }
}
