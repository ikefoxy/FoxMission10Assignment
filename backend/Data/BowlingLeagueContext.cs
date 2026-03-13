using BowlingLeagueApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BowlingLeagueApi.Data;

public class BowlingLeagueContext(DbContextOptions<BowlingLeagueContext> options) : DbContext(options)
{
    public DbSet<Bowler> Bowlers => Set<Bowler>();
    public DbSet<Team> Teams => Set<Team>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // These mappings line up our classes with the SQLite table names/keys.
        modelBuilder.Entity<Bowler>(entity =>
        {
            entity.ToTable("Bowlers");
            entity.HasKey(b => b.BowlerID);

            entity.HasOne(b => b.Team)
                .WithMany(t => t.Bowlers)
                .HasForeignKey(b => b.TeamID);
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.ToTable("Teams");
            entity.HasKey(t => t.TeamID);
        });
    }
}
