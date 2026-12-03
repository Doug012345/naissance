using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Naissances.Application.Abstractions;
using Naissances.Application.Naissances;

namespace Naissances.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<INaissanceRepository>();
            services.RemoveAll<IGenerateurNumeroActe>();
            services.RemoveAll<ILectureNaissances>();
            services.RemoveAll<TimeProvider>();

            services.AddSingleton<INaissanceRepository, DepotNaissancesFactice>();
            services.AddSingleton<IGenerateurNumeroActe, GenerateurNumeroFactice>();
            services.AddSingleton<ILectureNaissances, LectureNaissancesFactice>();
            services.AddSingleton<TimeProvider>(
                new HorlogeFixe(new DateTimeOffset(2026, 11, 18, 12, 0, 0, TimeSpan.Zero)));
        });
    }
}

internal sealed class LectureNaissancesFactice : ILectureNaissances
{
    public Task<PageResultat<NaissanceResumeDto>> RechercherAsync(
        RechercheNaissances requete,
        CancellationToken ct) =>
        Task.FromResult(new PageResultat<NaissanceResumeDto>([], requete.PageNormalisee,
            requete.TailleNormalisee, 0));

    public Task<NaissanceDetailDto?> ObtenirDetailAsync(Guid id, CancellationToken ct) =>
        Task.FromResult<NaissanceDetailDto?>(null);
}
