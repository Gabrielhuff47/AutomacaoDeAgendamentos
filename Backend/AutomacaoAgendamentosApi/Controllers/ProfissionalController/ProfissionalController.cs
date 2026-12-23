using AutomacaoAgendamentosApi.DTOs.Requests;
using AutomacaoAgendamentosApi.DTOs.Responses;
using AutomacaoAgendamentosApi.Extensions;
using AutomacaoAgendamentosApi.Mapper;
using AutomacaoAgendamentosApi.Security;
using DefaultNamespace;
using FastEndpoints;

namespace AutomacaoAgendamentosApi.Controllers;

public class CriarProfissionalEndpoint : Endpoint<ProfissionalRequest, ProfissionalResponse>
{
    private readonly IProfissionalService _profissionalService;

    public CriarProfissionalEndpoint(IProfissionalService profissionalService)
    {
        _profissionalService = profissionalService;
    }

    public override void Configure()
    {
        Post("/profissional");
        // TODO: depois de cadastrar o primeiro profissional administrador,
        // trocar AllowAnonymous() por Roles(Perfis.Admin).
        AllowAnonymous();
        Tags("Profissional");

        Description(d => d
            .Produces<ProfissionalResponse>(201)
            .ProducesProblem(400)
            .ProducesProblem(409));
    }

    public override async Task HandleAsync(ProfissionalRequest profissionalRequest, CancellationToken ct)
    {
        var profissionalEntity = profissionalRequest.ToEntity();

        var resultado = await _profissionalService.CriarProfissional(
            profissionalEntity, profissionalRequest.Usuario, profissionalRequest.Senha, ct);

        if (await resultado.EnviarErroSeFalhouAsync(HttpContext, ct))
            return;

        await Send.ResponseAsync(resultado.Dados!.ToResponse(), statusCode: 201, cancellation: ct);
    }
}

public class ExcluirProfissionalEndpoint : Endpoint<DeletarProfissionalRequest>
{
    private readonly IProfissionalService _profissionalService;

    public ExcluirProfissionalEndpoint(IProfissionalService profissionalService)
    {
        _profissionalService = profissionalService;
    }

    public override void Configure()
    {
        Delete("/profissional/{IdProfissional}");
        Roles(Perfis.Admin);
        Tags("Profissional");

        Description(d => d
            .Produces(204)
            .Produces(401)
            .Produces(403)
            .Produces(404)
            .Produces(409));
    }

    public override async Task HandleAsync(DeletarProfissionalRequest request, CancellationToken ct)
    {
        var resultado = await _profissionalService.DeletarProfissional(request.IdProfissional);

        if (await resultado.EnviarErroSeFalhouAsync(HttpContext, ct)) return;

        await Send.NoContentAsync(ct);
    }
}
