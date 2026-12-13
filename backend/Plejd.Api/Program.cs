using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Plejd.Api.ErrorHandling;
using Plejd.Infrastructure;
using Plejd.Infrastructure.Auth;
using Plejd.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Röj inte servertekniken i svarsheadern (minskar informationsläckage).
builder.WebHost.ConfigureKestrel(o => o.AddServerHeader = false);

// Lyssna på plattformens tilldelade port i drift (Render m.fl. sätter PORT); lokalt används launch-profilen.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

builder.Services.AddPlejdInfrastructure(builder.Configuration);

builder.Services
    .AddAuthentication(o =>
    {
        o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer();

// JWT-validering byggs från validerade JwtOptions (nyckel från user-secrets/miljövariabel).
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtOpt) =>
    {
        var jwt = jwtOpt.Value;
        bearer.MapInboundClaims = false;
        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "sub",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:5173"])
    .AllowAnyHeader()
    .AllowAnyMethod()));

var app = builder.Build();

// Säkerhetsheader på alla svar: hindra MIME-sniffning av svarskroppen.
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    await next();
});

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// Databas: migrera (Postgres i drift) eller skapa schema (SQLite i utveckling), sedan seed.
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PlejdDbContext>();
    if (DependencyInjection.UsesPostgres(app.Configuration))
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();

    var demoPwd = app.Configuration["Seed:DemoPassword"];
    if (!string.IsNullOrWhiteSpace(demoPwd))
        await DbSeeder.SeedAsync(scope.ServiceProvider, demoPwd);
}

app.Run();

/// <summary>Exponeras så att integrationstesterna (WebApplicationFactory) kan starta appen.</summary>
public partial class Program { }
