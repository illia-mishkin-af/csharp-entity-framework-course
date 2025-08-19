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

Console.WriteLine(nameof(CourseLevel.Advanced));

Console.WriteLine(context.Authors);