using EntityFrameworkProject;
using EntityFrameworkProject.Course;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = config.GetConnectionString("DefaultConnection");

var options = new DbContextOptionsBuilder<PlutoContext>()
    .UseSqlite(connectionString)
    .Options;

using var context = new PlutoContext(options);

Console.WriteLine("Hello World!");

context.Authors.Add(new Author
{
    Name = "John Doe",
    Courses = new List<Course>
    {
        new Course
        {
            Title = "Introduction to C#",
            Level = CourseLevel.Beginner,
            Tags = new List<Tag>
            {
                new Tag { Name = "C#" },
                new Tag { Name = "Programming" }
            }
        }
    }
});

Console.WriteLine(context.Authors);