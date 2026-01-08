using Microsoft.EntityFrameworkCore;

namespace Data_Access_Layer.Context;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<User> Users { get; set; }  
    public DbSet<Group> Groups { get; set; }
    public DbSet<Course> Courses { get; set; }
    
    
}