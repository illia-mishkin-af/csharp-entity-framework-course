using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace VideoGame;

public class VideoGameContextFactory : IDesignTimeDbContextFactory<VideoGameContext>
{
    public VideoGameContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var options = new DbContextOptionsBuilder<VideoGameContext>()
            .UseSqlite(config.GetConnectionString("DefaultConnection"))
            .Options;

        return new VideoGameContext(options);
    }
}