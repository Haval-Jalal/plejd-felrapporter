using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Plejd.Infrastructure.Data;

namespace Plejd.Tests;

/// <summary>
/// Startar API:t för integrationstester med en egen in-memory SQLite-databas (hålls öppen per factory).
/// Varje factory-instans = isolerad databas med färsk seed.
/// </summary>
public class PlejdWebAppFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public PlejdWebAppFactory() => _connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, cfg) =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Database:Provider"] = "Sqlite",
                ["Jwt:Issuer"] = "plejd-test",
                ["Jwt:Audience"] = "plejd-test",
                ["Jwt:Key"] = "test-signing-key-minst-32-tecken-0123456789",
                ["Jwt:LifetimeMinutes"] = "15",
                ["Seed:DemoPassword"] = "Test1234!"
            });
        });

        builder.ConfigureServices(services =>
        {
            // Ersätt den registrerade databasen med den öppna in-memory-anslutningen.
            var descriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<PlejdDbContext>)
                            || d.ServiceType == typeof(PlejdDbContext))
                .ToList();
            foreach (var d in descriptors) services.Remove(d);

            services.AddDbContext<PlejdDbContext>(o => o.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
