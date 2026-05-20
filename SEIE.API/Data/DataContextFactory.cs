using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SEIE.API.Data;

public class DataContextFactory : IDesignTimeDbContextFactory<DataContext>
{
    public DataContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<DataContext>();
        // Use the same connection as appsettings.json
        var conn = Environment.GetEnvironmentVariable("SEIE_CONNECTION")
                   ?? "Server=WINDY;Database=SEIE_RAG;Trusted_Connection=True;TrustServerCertificate=True;";
        optionsBuilder.UseSqlServer(conn);
        return new DataContext(optionsBuilder.Options);
    }
}
