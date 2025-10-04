
using Employee_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employees> Employee {  get; set; }
    }
}
