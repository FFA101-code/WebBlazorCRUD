using Microsoft.EntityFrameworkCore;

namespace Api.Service
{
    public class ApplicationDbContext : DbContext
    {  
     public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }
        public DbSet<Api.Model.Clients> Clients { get; set; }
    }
}
