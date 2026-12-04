using AutomacaoAgendamentos.Infrastructure.DataContext;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoAgendamentosApi.Controllers;

public class ProfissionalResumoResponse
{
    public int IdProfissional { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public int IdEstabelecimento { get; set; }
}

public class ListarProfissionaisEndpoint(AgendaDbContext context)
    : EndpointWithoutRequest<List<ProfissionalResumoResponse>>
{
    public override void Configure()
    {
        Get("/profissional");
        AllowAnonymous();
        Tags("Profissional");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var profissionais = await context.PROFISSIONAL
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .Select(p => new ProfissionalResumoResponse
            {
                IdProfissional = p.IdProfissional,
                Nome = p.Nome,
                Telefone = p.Telefone,
                IdEstabelecimento = p.IdEstabelecimento
            })
            .ToListAsync(ct);

        await Send.OkAsync(profissionais, ct);
    }
}
