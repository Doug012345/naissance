using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;
using System.Security.Claims;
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
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });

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

    public Task<VerificationDto?> VerifierAsync(string code, CancellationToken ct) =>
        Task.FromResult<VerificationDto?>(null);

    public Task<IReadOnlyList<RectificationDto>> ListerRectificationsAsync(
        Guid naissanceId,
        CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<RectificationDto>>([]);
}

internal sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var identite = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, "test"), new Claim(ClaimTypes.NameIdentifier, "test")],
            Scheme.Name);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identite), Scheme.Name);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
