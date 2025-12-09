using LINQQuerisWithContext.Models;
using Microsoft.EntityFrameworkCore;

namespace LINQQuerisWithContext.Data
{
    public class AppDBContext:DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        public DbSet<Employee>  Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().
                HasMany(d => d.Employees).
                WithOne(e => e.Department)
                .HasForeignKey(e => e.DeptId);
        }

    }
}
