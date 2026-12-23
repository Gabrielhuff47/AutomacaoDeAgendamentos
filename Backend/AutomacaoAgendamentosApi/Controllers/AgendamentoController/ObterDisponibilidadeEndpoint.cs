using AutomacaoAgendamentos.Domain.Shared;
using AutomacaoAgendamentos.Service.Interfaces;
using AutomacaoAgendamentosApi.DTOs.Requests;
using AutomacaoAgendamentosApi.DTOs.Responses;
using AutomacaoAgendamentosApi.Extensions;
using FastEndpoints;

namespace AutomacaoAgendamentosApi.Controllers.AgendamentoControllers;

public class ObterDisponibilidadeEndpoint(IAgendamentoService agendamentoService)
    : Endpoint<DisponibilidadeRequest, DisponibilidadeResponse>
{
    public override void Configure()
    {
        Get("/agendamento");
        AllowAnonymous();
        Tags("Agendamento");
    }

    public override async Task HandleAsync(DisponibilidadeRequest request, CancellationToken ct)
    {
        if (!DateOnly.TryParseExact(request.Data, "yyyy-MM-dd", out var data))
        {
            var dataInvalida = Result.Falha("Data inválida. Use o formato yyyy-MM-dd.");
            await dataInvalida.EnviarErroSeFalhouAsync(HttpContext, ct);
            return;
        }

        var resultado = await agendamentoService
            .ObterHorariosDisponiveis(request.IdProfissional, request.IdServico, data, ct);

        if (await resultado.EnviarErroSeFalhouAsync(HttpContext, ct))
            return;

        await Send.OkAsync(new DisponibilidadeResponse
        {
            Data = request.Data,
            Horarios = resultado.Dados!.Select(h => h.ToString(@"hh\:mm")).ToList()
        }, ct);
    }
}
