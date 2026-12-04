using AutomacaoAgendamentosApi.Extensions;
using AutomacaoAgendamentosApi.Mapper;
using DefaultNamespace;
using FastEndpoints;

namespace AutomacaoAgendamentosApi.Controllers;

public class ObterServicosPorProfissionalRequest
{
    public int IdProfissional { get; set; }
}

public class ObterServicosPorProfissionalEndpoint(IServicoService servicoService)
    : Endpoint<ObterServicosPorProfissionalRequest, List<ServicoResponse>>
{
    public override void Configure()
    {
        Get("/servicos");
        AllowAnonymous();
        Tags("Servico");
    }

    public override async Task HandleAsync(ObterServicosPorProfissionalRequest request, CancellationToken ct)
    {
        var resultado = await servicoService.ObterServicosPorProfissional(request.IdProfissional, ct);

        if (await resultado.EnviarErroSeFalhouAsync(HttpContext, ct))
            return;

        await Send.OkAsync(resultado.Dados!.Select(s => s.ToResponse()).ToList(), ct);
    }
}
