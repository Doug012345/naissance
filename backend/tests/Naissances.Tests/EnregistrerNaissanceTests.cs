using Naissances.Application.Naissances;
using Naissances.Domain.Naissances;

namespace Naissances.Tests;

public class EnregistrerNaissanceTests
{
    private static readonly DateTimeOffset Maintenant =
        new(2026, 11, 18, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Executer_sauvegarde_naissance_valide_et_retourne_son_id()
    {
        var depot = new DepotNaissancesFactice();
        var casUtilisation = new EnregistrerNaissance(
            depot,
            new GenerateurNumeroFactice(),
            new HorlogeFixe(Maintenant));

        var commande = new EnregistrerNaissanceCommande(
            " Léa ",
            " tremblay ",
            Sexe.Feminin,
            Maintenant.AddHours(-5).UtcDateTime,
            "CHU Sainte-Justine",
            "Montréal",
            "Montréal",
            3400,
            50.5m,
            new ParentCommande("Marie", "Tremblay", new DateOnly(1994, 3, 2)),
            null);

        var id = await casUtilisation.ExecuterAsync(commande, CancellationToken.None);

        Assert.Equal(id, depot.Naissance?.Id);
        Assert.True(depot.SauvegardeAppelee);
        Assert.Equal("Léa", depot.Naissance?.Enfant.Prenom);
        Assert.Equal("TREMBLAY", depot.Naissance?.Enfant.Nom);
        Assert.Equal("N-2026-000001", depot.Naissance?.NumeroActe);
    }
}
