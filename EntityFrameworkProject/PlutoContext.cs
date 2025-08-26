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
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new CourseConfiguration());

        modelBuilder.Entity<Course.Course>()
            .HasData(
                new Course.Course
                {
                    Id = 1,
                    Name = "C# Basics",
                    Description = "Description for C# Basics",
                    Level = CourseLevel.Beginner,
                    FullPrice = 49,
                    AuthorId = 1,
                    DatePublished = new DateTime(2023, 1, 15)
                },
                new Course.Course
                {
                    Id = 2,
                    Name = "C# Intermediate",
                    Description = "Description for C# Intermediate",
                    Level = CourseLevel.Intermediate,
                    FullPrice = 99,
                    AuthorId = 1,
                    DatePublished = new DateTime(2023, 3, 10)
                }
            );

        modelBuilder.Entity<Author>()
            .HasData(
                new Author
                {
                    Id = 1,
                    Name = "John Doe"
                }
            );
    }
}