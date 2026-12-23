using AutomacaoAgendamentos.Service.Interfaces;
using AutomacaoAgendamentosApi.DTOs.Requests;
using AutomacaoAgendamentosApi.DTOs.Responses;
using AutomacaoAgendamentosApi.Extensions;
using AutomacaoAgendamentosApi.Mapper;
using FastEndpoints;

namespace AutomacaoAgendamentosApi.Controllers;

/// <summary>
/// Cadastro opcional do cliente (criação de conta com login e senha).
/// O cliente continua podendo agendar sem conta, pelo WhatsApp ou chatbot.
/// </summary>
public class CadastrarClienteEndpoint(IClienteService clienteService) : Endpoint<CadastroClienteRequest, ClienteResponse>
{
    public override void Configure()
    {
        Post("/cliente/cadastro");
        AllowAnonymous();
        Tags("Cliente");

        Description(d => d
            .Produces<ClienteResponse>(201)
            .ProducesProblem(400)
            .ProducesProblem(409));
    }

    public override async Task HandleAsync(CadastroClienteRequest request, CancellationToken ct)
    {
        var resultado = await clienteService.CadastrarConta(request.ToEntity(), request.Login, request.Senha, ct);

        if (await resultado.EnviarErroSeFalhouAsync(HttpContext, ct))
            return;

        await Send.ResponseAsync(resultado.Dados!.ToResponse(), statusCode: 201, cancellation: ct);
    }
}
