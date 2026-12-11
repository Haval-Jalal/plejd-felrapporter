using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Plejd.Domain;
using Plejd.Infrastructure.Identity;

namespace Plejd.Infrastructure.Data;

/// <summary>
/// Lägger in grunddata och demokonton (idempotent). Lösenordet för demokontona
/// anges via konfig (Seed:DemoPassword) och dokumenteras i README – inga hemligheter hårdkodas.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp, string demoPassword)
    {
        var db = sp.GetRequiredService<PlejdDbContext>();
        var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roller.Alla)
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new IdentityRole(role));

        if (!await db.Foretag.AnyAsync())
        {
            db.Foretag.AddRange(
                new Foretag { Namn = "Elbolaget AB" },
                new Foretag { Namn = "El & VVS i Väst" });
            await db.SaveChangesAsync();
        }

        if (!await db.Produkter.AnyAsync())
        {
            db.Produkter.AddRange(
                new Produkt { Modell = "DIM-02", Artikelnummer = "PL-DIM-02" },
                new Produkt { Modell = "RELE-01", Artikelnummer = "PL-RELE-01" },
                new Produkt { Modell = "MOT-01", Artikelnummer = "PL-MOT-01" },
                new Produkt { Modell = "PWR-01", Artikelnummer = "PL-PWR-01" });
            await db.SaveChangesAsync();
        }

        var elbolaget = await db.Foretag.FirstAsync(f => f.Namn == "Elbolaget AB");
        var elvvs = await db.Foretag.FirstAsync(f => f.Namn == "El & VVS i Väst");

        await EnsureUser(userMgr, "anna@elbolaget.se", Roller.Elektriker, demoPassword, elbolaget.Id);
        await EnsureUser(userMgr, "bjorn@elvvs.se", Roller.Elektriker, demoPassword, elvvs.Id);
        await EnsureUser(userMgr, "support@plejd.se", Roller.Support, demoPassword, null);
        await EnsureUser(userMgr, "kvalitet@plejd.se", Roller.Kvalitet, demoPassword, null);
    }

    private static async Task EnsureUser(UserManager<ApplicationUser> userMgr,
        string email, string role, string password, int? foretagId)
    {
        if (await userMgr.FindByEmailAsync(email) is not null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            ForetagId = foretagId
        };
        var result = await userMgr.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"Kunde inte skapa demokonto {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        await userMgr.AddToRoleAsync(user, role);
    }
}
