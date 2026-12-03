using System.Net;
using System.Net.Http.Json;
using Naissances.Application.Naissances;
using Naissances.Domain.Naissances;

namespace Naissances.Tests;

public class NaissancesApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public NaissancesApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_retourne_ok()
    {
        var reponse = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, reponse.StatusCode);
        Assert.Equal("OK", await reponse.Content.ReadFromJsonAsync<string>());
    }

    [Fact]
    public async Task Creer_naissance_valide_retourne_201()
    {
        var commande = new EnregistrerNaissanceCommande(
            "Léa",
            "Tremblay",
            Sexe.Feminin,
            new DateTime(2026, 11, 18, 7, 0, 0, DateTimeKind.Utc),
            "CHU Sainte-Justine",
            "Montréal",
            "Montréal",
            3400,
            50.5m,
            new ParentCommande("Marie", "Tremblay", new DateOnly(1994, 3, 2)),
            null);

        var reponse = await _client.PostAsJsonAsync("/api/naissances/", commande);

        Assert.Equal(HttpStatusCode.Created, reponse.StatusCode);
        Assert.NotNull(reponse.Headers.Location);
    }

    [Fact]
    public async Task Creer_naissance_invalide_retourne_422()
    {
        var commande = new EnregistrerNaissanceCommande(
            "Léa",
            "Tremblay",
            Sexe.Feminin,
            new DateTime(2026, 11, 18, 7, 0, 0, DateTimeKind.Utc),
            "CHU Sainte-Justine",
            "Montréal",
            "Montréal",
            299,
            50.5m,
            new ParentCommande("Marie", "Tremblay", new DateOnly(1994, 3, 2)),
            null);

        var reponse = await _client.PostAsJsonAsync("/api/naissances/", commande);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, reponse.StatusCode);
    }
}
