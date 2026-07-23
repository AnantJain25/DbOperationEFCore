using DbEFCore.Data;
using Microsoft.EntityFrameworkCore;

namespace DbEFCore.Database
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> contextOptions) : base(contextOptions)
        { 
        
        }

        public DbSet<Book> books { get; set; }
    }
}
