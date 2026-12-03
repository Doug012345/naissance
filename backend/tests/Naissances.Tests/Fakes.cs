using Naissances.Application.Abstractions;
using Naissances.Application.Naissances;
using Naissances.Domain.Naissances;

namespace Naissances.Tests;

internal sealed class DepotNaissancesFactice : INaissanceRepository
{
    public Naissance? Naissance { get; private set; }
    public bool SauvegardeAppelee { get; private set; }

    public void Ajouter(Naissance naissance) => Naissance = naissance;

    public Task<Naissance?> ObtenirAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Naissance?.Id == id ? Naissance : null);

    public Task<int> CompterDelivrancesAsync(Guid naissanceId, CancellationToken ct) =>
        Task.FromResult(0);

    public void AjouterDelivrance(DelivranceCertificat delivrance)
    {
    }

    public void AjouterRectification(RectificationNaissance rectification)
    {
    }

    public void DefinirVersionAttendue(Naissance naissance, byte[] version)
    {
    }

    public Task SauvegarderAsync(CancellationToken ct)
    {
        SauvegardeAppelee = true;
        return Task.CompletedTask;
    }
}

internal sealed class GenerateurNumeroFactice : IGenerateurNumeroActe
{
    public Task<string> ProchainAsync(int annee, CancellationToken ct) =>
        Task.FromResult($"N-{annee}-000001");
}

internal sealed class HorlogeFixe(DateTimeOffset instant) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => instant;
}
