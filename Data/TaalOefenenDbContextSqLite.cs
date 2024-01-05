using Infrastructure.NET.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.SqLite.Data;

public class TaalOefenenDbContextSqLite : DbContext
{
    private IConfigurationRoot config = null!;
    
    public DbSet<WoordCombinatie> WoordCombinaties { get; set; } = null!;
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        string connectionString = Environment.GetEnvironmentVariable("Database")!;        
        if(connectionString == null)
        {
            Console.WriteLine("No connection string available in environment");
            config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetParent(AppContext.BaseDirectory)!.FullName)
                .AddJsonFile("appsettings.json")
                .Build();
            connectionString = config.GetConnectionString("default");
        }
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(connectionString);
        }
    }
}
