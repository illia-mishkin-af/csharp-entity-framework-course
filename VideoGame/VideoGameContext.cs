using Microsoft.EntityFrameworkCore;
using VideoGame.VideoGame;

namespace VideoGame;

public class VideoGameContext : DbContext
{
    public VideoGameContext(DbContextOptions<VideoGameContext> options)
        : base(options)
    {
    }

    public DbSet<Video> Videos { get; set; }
    public DbSet<Genre> Genres { get; set; }
}