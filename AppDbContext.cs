using Microsoft.EntityFrameworkCore;

namespace joshcw.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Event> Events { get; set; }   
        public DbSet<Registration> Registrations { get; set; }
    }
}
