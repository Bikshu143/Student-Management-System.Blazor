using Microsoft.EntityFrameworkCore;

namespace StudMngSystem.Api.Data
{
    public class AppDbContext(DbContextOptions options):DbContext(options)
    {
        public DbSet<User> User { get; set; } 
        public DbSet<Department> Department { get; set; }
        public DbSet<Student> Student { get; set; }
    }
}
