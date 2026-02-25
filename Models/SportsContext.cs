using Microsoft.EntityFrameworkCore;

namespace Lab1_SportsLeague.Models
{
    public class SportsContext : DbContext
    {
        public SportsContext(DbContextOptions<SportsContext> options)
            : base(options)
        {
        }

        public DbSet<Team> Teams { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Contract> Contracts { get; set; }
    }
}