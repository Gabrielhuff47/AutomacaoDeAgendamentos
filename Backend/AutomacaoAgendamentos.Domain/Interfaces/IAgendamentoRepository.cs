using AutomacaoAgendamentos.Domain.Entities;

namespace AutomacaoAgendamentos.Domain.Interfaces;

public interface IAgendamentoRepository
{
    Task<AgendamentoEntity> CriarAgendamento(AgendamentoEntity agenda);
    Task<AgendamentoEntity?> ObterAgendamentoPorId(int idAgendamento, CancellationToken cancellationToken);
    Task AlterarSituacaoAgendamento(AgendamentoEntity agendamento, CancellationToken cancellationToken);
    Task<List<AgendamentoEntity>> ObterAtivosDoDia(int idProfissional, DateOnly data, CancellationToken cancellationToken);
    Task<bool> ExisteConflitoHorario(int idProfissional, DateOnly data, TimeSpan horaInicio, TimeSpan horaFim, CancellationToken cancellationToken);
    Task<AgendamentoEntity> RemarcarAgendamento(AgendamentoEntity agendamentoOriginal, AgendamentoEntity novoAgendamento, CancellationToken cancellationToken);
}
