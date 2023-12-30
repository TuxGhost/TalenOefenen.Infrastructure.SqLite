using Infrastructure.NET;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.SqLite.Data;

public class TaalOefenenDbContextSqLite : TaalOefenenDbContext
{
    private IConfigurationRoot config = null!;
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
