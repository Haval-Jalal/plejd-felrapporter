using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Plejd.Infrastructure.Auth;
using Plejd.Infrastructure.Data;
using Plejd.Infrastructure.Identity;
using Plejd.Infrastructure.Services;

namespace Plejd.Infrastructure;

public static class DependencyInjection
{
    public const string PostgresProvider = "Postgres";

    public static IServiceCollection AddPlejdInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        // JWT-nyckeln valideras vid uppstart – appen vägrar starta utan giltig nyckel (≥32 tecken).
        services.AddOptions<JwtOptions>()
            .Bind(config.GetSection(JwtOptions.Section))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var provider = config["Database:Provider"] ?? "Sqlite";
        var cs = config.GetConnectionString("Default") ?? "Data Source=plejd.db";
        services.AddDbContext<PlejdDbContext>(o =>
        {
            if (provider.Equals(PostgresProvider, StringComparison.OrdinalIgnoreCase))
                o.UseNpgsql(NormalizePostgres(cs));
            else
                o.UseSqlite(cs);
        });

        services.AddIdentity<ApplicationUser, IdentityRole>(o =>
        {
            o.User.RequireUniqueEmail = true;
            o.Password.RequiredLength = 8;
            o.Lockout.MaxFailedAccessAttempts = 5;                  // MB-5: brute force låses efter 5 försök
            o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            o.Lockout.AllowedForNewUsers = true;
        })
        .AddEntityFrameworkStores<PlejdDbContext>()
        .AddDefaultTokenProviders();

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IInstallationService, InstallationService>();
        services.AddScoped<IProduktKatalogService, ProduktKatalogService>();
        services.AddScoped<IFelrapportService, FelrapportService>();
        services.AddScoped<IStatistikService, StatistikService>();

        return services;
    }

    public static bool UsesPostgres(IConfiguration config) =>
        (config["Database:Provider"] ?? "Sqlite").Equals(PostgresProvider, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Render (och många PaaS) levererar anslutningssträngen som en URL (postgres://user:pass@host:port/db).
    /// Npgsql vill ha nyckel/värde-format – konvertera vid behov. Redan korrekt sträng lämnas orörd.
    /// </summary>
    internal static string NormalizePostgres(string connectionString)
    {
        if (!connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            return connectionString;

        var uri = new Uri(connectionString);
        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "",
            SslMode = Npgsql.SslMode.Require
        };
        return builder.ConnectionString;
    }
}
