using EntityFrameworkProject.Course;
using EntityFrameworkProject.EntityConfigurations;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkProject;

public class PlutoContext : DbContext
{
    public PlutoContext(DbContextOptions<PlutoContext> options)
        : base(options)
    {
    }

    public DbSet<Course.Course> Courses { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Tag> Tags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CourseConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}