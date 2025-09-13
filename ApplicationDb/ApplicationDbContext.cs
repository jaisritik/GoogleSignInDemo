using GoogleSignInDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace GoogleSignInDemo.ApplicationDb
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

       public DbSet<Employee> Employees { get; set; }
    }
}
