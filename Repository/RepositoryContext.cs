using CyberSportTeams.Models;
using CyberSportTeams.Repository.Configuration;
using Microsoft.EntityFrameworkCore;

namespace CyberSportTeams.Repository
{
    public class RepositoryContext : DbContext
    {
        public RepositoryContext(DbContextOptions options) : base(options) { }

        // DB sets

        public DbSet<Composition> Compositions { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<PlayerGame> PlayerGames { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CompositionConfiguration());
            modelBuilder.ApplyConfiguration(new GameConfiguration());
            modelBuilder.ApplyConfiguration(new PlayerConfiguration());
            modelBuilder.ApplyConfiguration(new PlayerGameConfiguration());
            modelBuilder.ApplyConfiguration(new TeamConfiguration());

            modelBuilder.Entity<Player>().HasOne(p => p.Composition).WithMany(t => t.Players).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
