using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using EntityFrameworkProject;

public class PlutoContextFactory : IDesignTimeDbContextFactory<PlutoContext>
{
    public PlutoContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var options = new DbContextOptionsBuilder<PlutoContext>()
            .UseSqlite(config.GetConnectionString("DefaultConnection"))
            .Options;

        return new PlutoContext(options);
    }
}