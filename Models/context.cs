using Microsoft.EntityFrameworkCore;

namespace mis6.Models
{
    public class Mis6Context : DbContext
    {
        public Mis6Context(DbContextOptions<Mis6Context> options) : base (options) {}

        public DbSet<Film> Films { get; set; }
    }

}
