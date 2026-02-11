using Microsoft.EntityFrameworkCore;

namespace WebAPI1.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base()
        {

        }
    }
}
