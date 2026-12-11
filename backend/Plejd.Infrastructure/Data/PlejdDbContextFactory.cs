using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Plejd.Infrastructure.Data;

/// <summary>
/// Design-time-factory så att <c>dotnet ef migrations</c> kan skapa migreringar mot PostgreSQL
/// (produktionsdatabasen). Connection-strängen används bara vid migreringsgenerering, inte i drift.
/// </summary>
public class PlejdDbContextFactory : IDesignTimeDbContextFactory<PlejdDbContext>
{
    public PlejdDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PlejdDbContext>()
            .UseNpgsql("Host=localhost;Database=plejd;Username=postgres;Password=postgres")
            .Options;
        return new PlejdDbContext(options);
    }
}
