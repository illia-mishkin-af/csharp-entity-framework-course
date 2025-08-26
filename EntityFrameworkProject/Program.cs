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

var query =
    from author in context.Authors
    from course in context.Courses
    select new
    {
        AuthorName = author.Name,
        CourseName = course.Name
    };

foreach (var item in query)
{
    Console.WriteLine($"{item.AuthorName} - {item.CourseName}");
}