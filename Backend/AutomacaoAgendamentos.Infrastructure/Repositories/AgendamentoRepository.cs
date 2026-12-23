using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Domain.Shared.Enums;
using AutomacaoAgendamentos.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoAgendamentos.Infrastructure.Repositories;

public class AgendamentoRepository(AgendaDbContext context) : IAgendamentoRepository
{
    private const int cancelado = (int)TipoSituacao.CANCELADO;
    private const int remarcado = (int)TipoSituacao.REMARCADO;

    public async Task<AgendamentoEntity> CriarAgendamento(AgendamentoEntity agendamento)
    {
        context.AGENDAMENTO.Add(agendamento);
        await context.SaveChangesAsync();
        return agendamento;
    }

    public Task<AgendamentoEntity?> ObterAgendamentoPorId(int idAgendamento, CancellationToken ct = default) =>
        context.AGENDAMENTO
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.IdAgendamento == idAgendamento, ct);

    public async Task AlterarSituacaoAgendamento(AgendamentoEntity agendamento, CancellationToken ct = default)
    {
        context.AGENDAMENTO.Update(agendamento);
        await context.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Devolve os agendamentos ativos do profissional em uma data.
    /// Agendamentos CANCELADOS ou REMARCADOS liberam o horário e não são considerados.
    /// </summary>
    public Task<List<AgendamentoEntity>> ObterAtivosDoDia(int idProfissional, DateOnly data, CancellationToken ct = default) =>
        context.AGENDAMENTO
            .AsNoTracking()
            .Where(a =>
                a.IdProfissional == idProfissional &&
                a.Data == data &&
                a.IdSituacao != cancelado &&
                a.IdSituacao != remarcado)
            .ToListAsync(ct);

    /// <summary>
    /// Verifica se já existe algum agendamento ativo do profissional, na mesma data,
    /// que se sobreponha ao intervalo [horaInicio, horaFim).
    /// Agendamentos CANCELADOS ou REMARCADOS liberam o horário e não são considerados.
    /// Um serviço pode começar exatamente quando o anterior termina (ex.: termina 10:00, próximo começa 10:00).
    /// </summary>
    public async Task<bool> ExisteConflitoHorario(int idProfissional, DateOnly data, TimeSpan horaInicio, TimeSpan horaFim, CancellationToken ct = default)
    {
        var existeConflito = await context.AGENDAMENTO
            .AnyAsync(a =>
                a.IdProfissional == idProfissional &&
                a.Data == data &&
                a.IdSituacao != cancelado &&
                a.IdSituacao != remarcado &&
                a.HoraInicio < horaFim &&
                a.HoraFim > horaInicio, ct);

        return existeConflito;
    }

    /// <summary>
    /// Marca o agendamento original como REMARCADO e cria o novo agendamento.
    /// As duas operações são gravadas no mesmo SaveChanges, ou seja, numa única transação:
    /// ou as duas acontecem, ou nenhuma.
    /// </summary>
    public async Task<AgendamentoEntity> RemarcarAgendamento(AgendamentoEntity agendamentoOriginal, AgendamentoEntity novoAgendamento, CancellationToken ct = default)
    {
        context.AGENDAMENTO.Update(agendamentoOriginal);
        context.AGENDAMENTO.Add(novoAgendamento);
        await context.SaveChangesAsync(ct);
        return novoAgendamento;
    }
}
