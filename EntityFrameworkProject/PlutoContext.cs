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

        modelBuilder.Entity<Tag>()
            .HasData(
                new Tag()
                {
                    Id = 1,
                    Name = "C#"
                },
                new Tag()
                {
                    Id = 2,
                    Name = "Programming"
                }
            );
        
        modelBuilder.Entity<Author>()
            .HasData(
                new Author
                {
                    Id = 1,
                    Name = "John Doe"
                },
                new Author
                {
                    Id = 2,
                    Name = "Jane Smith"
                },
                new Author
                {
                    Id = 3,
                    Name = "Emily Johnson"
                }
            );
        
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
                },
                new Course.Course
                {
                    Id = 3,
                    Name = "C# Advanced",
                    Description = "Description for C# Advanced",
                    Level = CourseLevel.Advanced,
                    FullPrice = 149,
                    AuthorId = 2,
                    DatePublished = new DateTime(2023, 5, 5)
                },
                new Course.Course
                {
                    Id = 4,
                    Name = "EF Core Basics",
                    Description = "Description for EF Core Basics",
                    Level = CourseLevel.Beginner,
                    FullPrice = 59,
                    AuthorId = 3,
                    DatePublished = new DateTime(2023, 2, 20)
                },
                new Course.Course
                {
                    Id = 5,
                    Name = "ASP.NET Core Basics",
                    Description = "Description for ASP.NET Core Basics",
                    Level = CourseLevel.Beginner,
                    FullPrice = 79,
                    AuthorId = 2,
                    DatePublished = new DateTime(2023, 4, 15)
                }
            );

        modelBuilder.Entity("CourseTags").HasData(
            new { CourseId = 1, TagId = 1 },
            new { CourseId = 1, TagId = 2 },
            new { CourseId = 2, TagId = 1 }
        );
    }
}