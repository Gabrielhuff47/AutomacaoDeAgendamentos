using AutomacaoAgendamentos.Infrastructure.DataContext;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoAgendamentosApi.Controllers;

public class TiposServicoRequest
{
    public int IdProfissional { get; set; }
}

public class TipoServicoResponse
{
    public int IdTipoServico { get; set; }
    public string Nome { get; set; } = string.Empty;
}

public class ListarTiposServicoEndpoint(AgendaDbContext context)
    : Endpoint<TiposServicoRequest, List<TipoServicoResponse>>
{
    public override void Configure()
    {
        Get("/tipos-servicos");
        AllowAnonymous();
        Tags("Servico");
    }

    public override async Task HandleAsync(TiposServicoRequest request, CancellationToken ct)
    {
        var consulta = from tipo in context.TIPO_SERVICO.AsNoTracking()
                       join categoria in context.CATEGORIA_SERVICO.AsNoTracking()
                           on tipo.IdCategoriaServico equals categoria.IdCategoriaServico
                       select new { tipo, categoria };

        if (request.IdProfissional > 0)
            consulta = consulta.Where(x => x.categoria.IdProfissional == request.IdProfissional);

        var tipos = await consulta
            .OrderBy(x => x.tipo.Nome)
            .Select(x => new TipoServicoResponse
            {
                IdTipoServico = x.tipo.IdTipoServico,
                Nome = x.tipo.Nome
            })
            .ToListAsync(ct);

        await Send.OkAsync(tipos, ct);
    }
}
