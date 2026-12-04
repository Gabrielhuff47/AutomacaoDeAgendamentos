using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Shared;

namespace AutomacaoAgendamentos.Service.Interfaces;

public interface IAgendamentoService
{
    Task<Result<AgendamentoEntity>> CriarAgendamento(AgendamentoEntity agenda, CancellationToken ct = default);
    Task<Result<AgendamentoEntity>> ObterAgendamentoPorId(int idAgendamento, CancellationToken ct = default);
    Task<Result<AgendamentoEntity>> AlterarSituacaoAgendamento(int idAgendamento, int idSituacao, string usuario, CancellationToken ct = default);
    Task<Result<List<TimeSpan>>> ObterHorariosDisponiveis(int idProfissional, int idServico, DateOnly data, CancellationToken ct = default);
    Task<Result<AgendamentoEntity>> RemarcarAgendamento(int idAgendamento, DateOnly novaData, TimeSpan novaHoraInicio, string usuario, CancellationToken ct = default);
}
