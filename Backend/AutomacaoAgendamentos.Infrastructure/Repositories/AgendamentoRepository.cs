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
}
