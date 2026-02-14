using Microsoft.EntityFrameworkCore;


namespace MIDTERM_A1_BasicAuth.Data
{
    public class BasicAuthDBContext : DbContext
    {
        public BasicAuthDBContext(DbContextOptions<BasicAuthDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
