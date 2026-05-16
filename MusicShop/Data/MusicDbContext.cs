using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MusicShop.Entities;

public class MusicDbContext : DbContext
{
    public DbSet<Record> Records { get; set; }

    public MusicDbContext() { }

    public MusicDbContext(DbContextOptions<MusicDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
        }
    }
}