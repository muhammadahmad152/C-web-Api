using Microsoft.EntityFrameworkCore;
using Ahmad_web_api.Models.Entity;

namespace WebApplication_WebApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Student Table
        public DbSet<Student> Students { get; set; }
    }
}
