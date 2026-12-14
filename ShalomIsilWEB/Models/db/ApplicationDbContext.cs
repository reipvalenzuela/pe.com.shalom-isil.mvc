using Microsoft.EntityFrameworkCore;

namespace ShalomIsilWEB.Models.db
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        //por cada modelo generado debemos de realizar un DbSet
        public DbSet<Rol> rol { get; set; }
    }
}
