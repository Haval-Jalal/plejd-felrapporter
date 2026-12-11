using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Plejd.Tests;

public static class TestClientExtensions
{
    private record LoginDto(string Token, string Role, string Email, int? CompanyId);
    private record MeDto(string UserId, string Email, string Role, int? CompanyId);

    /// <summary>Loggar in och returnerar en klient med Bearer-token satt.</summary>
    public static async Task<HttpClient> InloggadAsync(this PlejdWebAppFactory factory, string email, string password = "Test1234!")
    {
        var client = factory.CreateClient();
        var resp = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        resp.EnsureSuccessStatusCode();
        var token = (await resp.Content.ReadFromJsonAsync<LoginDto>())!.Token;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    /// <summary>Hämtar den inloggade klientens företags-id (från /api/me).</summary>
    public static async Task<int?> MittForetagIdAsync(this HttpClient client)
    {
        var me = await client.GetFromJsonAsync<MeDto>("/api/me");
        return me!.CompanyId;
    }
}
