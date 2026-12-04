using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Domain.Shared;
using AutomacaoAgendamentos.Domain.Shared.Enums;
using AutomacaoAgendamentos.Service.Interfaces;

namespace AutomacaoAgendamentos.Service.Services;

public class AgendamentoService(
    IAgendamentoRepository agendamentoRepository,
    IServicoRepository servicoRepository,
    IAgendaRepository agendaRepository,
    IClienteRepository clienteRepository) : IAgendamentoService
{
    private static readonly TimeSpan IntervaloEntreHorarios = TimeSpan.FromMinutes(30);

    public async Task<Result<AgendamentoEntity>> CriarAgendamento(AgendamentoEntity agendamentoEntity, CancellationToken ct = default)
    {
        var validacao = await ValidarHorarioDisponivel(
            agendamentoEntity.IdProfissional,
            agendamentoEntity.IdServico,
            agendamentoEntity.Data,
            agendamentoEntity.HoraInicio,
            ct);

        if (!validacao.Sucesso)
            return Result<AgendamentoEntity>.Falha(validacao.Mensagem, validacao.TipoErro);

        var telefone = new string(agendamentoEntity.TelefoneCliente.Where(char.IsDigit).ToArray());
        if (telefone.Length == 0)
            return Result<AgendamentoEntity>.Falha("Informe o telefone do cliente.");

        agendamentoEntity.TelefoneCliente = telefone;

        if (agendamentoEntity.IdCliente <= 0)
        {
            var cliente = await clienteRepository.ObterPorTelefone(telefone, ct)
                ?? await clienteRepository.CriarCliente(new ClienteEntity
                {
                    Nome = agendamentoEntity.NomeCliente,
                    Telefone = telefone,
                    UsuarioAtualizacao = agendamentoEntity.UsuarioAtualizacao
                }, ct);

            agendamentoEntity.IdCliente = cliente.IdCliente;
        }

        agendamentoEntity.HoraFim = validacao.Dados;
        agendamentoEntity.IdSituacao = (int)TipoSituacao.AGENDADO;

        var agendamentoCriado = await agendamentoRepository.CriarAgendamento(agendamentoEntity);
        return Result<AgendamentoEntity>.Ok(agendamentoCriado);
    }

    public async Task<Result<AgendamentoEntity>> ObterAgendamentoPorId(int idAgendamento, CancellationToken ct = default)
    {
        var agendamento = await agendamentoRepository.ObterAgendamentoPorId(idAgendamento, ct);

        return agendamento is null
            ? Result<AgendamentoEntity>.Falha("Agendamento não encontrado.", TipoErro.NaoEncontrado)
            : Result<AgendamentoEntity>.Ok(agendamento);
    }

    public async Task<Result<AgendamentoEntity>> AlterarSituacaoAgendamento(int idAgendamento, int idSituacao, string usuario, CancellationToken ct = default)
    {
        if (!Enum.IsDefined(typeof(TipoSituacao), idSituacao))
            return Result<AgendamentoEntity>.Falha("Situação inválida.");

        if (idSituacao == (int)TipoSituacao.REMARCADO)
            return Result<AgendamentoEntity>.Falha(
                "Para remarcar, utilize o endpoint de remarcação informando a nova data e horário.",
                TipoErro.RegraDeNegocio);

        var agendamento = await agendamentoRepository.ObterAgendamentoPorId(idAgendamento, ct);

        if (agendamento is null)
            return Result<AgendamentoEntity>.Falha("Agendamento não encontrado.", TipoErro.NaoEncontrado);

        if (!EstaAtivo(agendamento))
            return Result<AgendamentoEntity>.Falha(
                "Agendamento já está cancelado, finalizado ou remarcado.",
                TipoErro.RegraDeNegocio);

        agendamento.IdSituacao = idSituacao;
        agendamento.UsuarioAtualizacao = usuario;
        agendamento.DataAtualizacao = DateTime.Now;

        await agendamentoRepository.AlterarSituacaoAgendamento(agendamento, ct);
        return Result<AgendamentoEntity>.Ok(agendamento);
    }

    /// <summary>
    /// Remarca um agendamento: o original passa para a situação REMARCADO (mantendo o histórico)
    /// e um novo agendamento é criado com a nova data/horário, para o mesmo cliente, profissional e serviço.
    /// O novo horário passa pelas mesmas validações da criação (data passada, expediente e conflito).
    /// </summary>
    public async Task<Result<AgendamentoEntity>> RemarcarAgendamento(int idAgendamento, DateOnly novaData, TimeSpan novaHoraInicio, string usuario, CancellationToken ct = default)
    {
        var agendamentoOriginal = await agendamentoRepository.ObterAgendamentoPorId(idAgendamento, ct);

        if (agendamentoOriginal is null)
            return Result<AgendamentoEntity>.Falha("Agendamento não encontrado.", TipoErro.NaoEncontrado);

        if (!EstaAtivo(agendamentoOriginal))
            return Result<AgendamentoEntity>.Falha(
                "Só é possível remarcar agendamentos que estão agendados ou confirmados.",
                TipoErro.RegraDeNegocio);

        if (agendamentoOriginal.Data == novaData && agendamentoOriginal.HoraInicio == novaHoraInicio)
            return Result<AgendamentoEntity>.Falha(
                "A nova data e horário são iguais aos do agendamento atual.",
                TipoErro.RegraDeNegocio);

        var validacao = await ValidarHorarioDisponivel(
            agendamentoOriginal.IdProfissional,
            agendamentoOriginal.IdServico,
            novaData,
            novaHoraInicio,
            ct);

        if (!validacao.Sucesso)
            return Result<AgendamentoEntity>.Falha(validacao.Mensagem, validacao.TipoErro);

        agendamentoOriginal.IdSituacao = (int)TipoSituacao.REMARCADO;
        agendamentoOriginal.UsuarioAtualizacao = usuario;
        agendamentoOriginal.DataAtualizacao = DateTime.Now;

        var novoAgendamento = new AgendamentoEntity
        {
            IdProfissional = agendamentoOriginal.IdProfissional,
            IdServico = agendamentoOriginal.IdServico,
            IdCliente = agendamentoOriginal.IdCliente,
            NomeCliente = agendamentoOriginal.NomeCliente,
            TelefoneCliente = agendamentoOriginal.TelefoneCliente,
            Data = novaData,
            HoraInicio = novaHoraInicio,
            HoraFim = validacao.Dados,
            IdSituacao = (int)TipoSituacao.AGENDADO,
            UsuarioAtualizacao = usuario
        };

        var agendamentoRemarcado = await agendamentoRepository.RemarcarAgendamento(agendamentoOriginal, novoAgendamento, ct);
        return Result<AgendamentoEntity>.Ok(agendamentoRemarcado);
    }

    /// <summary>
    /// Lista os horários de início livres de um profissional em uma data, para um serviço.
    /// Os horários saem de 30 em 30 minutos dentro de cada período de expediente, e só entram
    /// os que têm o serviço inteiro dentro do período, sem conflito com agendamento ativo
    /// e sem estar no passado (mesmas regras de ValidarHorarioDisponivel).
    /// </summary>
    public async Task<Result<List<TimeSpan>>> ObterHorariosDisponiveis(int idProfissional, int idServico, DateOnly data, CancellationToken ct = default)
    {
        var servico = await servicoRepository.ObterPorId(idServico, ct);

        if (servico is null)
            return Result<List<TimeSpan>>.Falha("Serviço não encontrado.", TipoErro.NaoEncontrado);

        if (servico.IdProfissional != idProfissional)
            return Result<List<TimeSpan>>.Falha("O serviço informado não pertence a este profissional.", TipoErro.RegraDeNegocio);

        var expedientes = await agendaRepository.ObterExpedienteDoDia(idProfissional, data.DayOfWeek, ct);
        var agendamentosAtivos = await agendamentoRepository.ObterAtivosDoDia(idProfissional, data, ct);
        var agora = DateTime.Now;
        var horariosDisponiveis = new List<TimeSpan>();

        foreach (var expediente in expedientes)
        {
            for (var horaInicio = expediente.HoraInicio;
                 CalculaHoraFim(horaInicio, servico.Duracao) <= expediente.HoraFim;
                 horaInicio += IntervaloEntreHorarios)
            {
                var horaFim = CalculaHoraFim(horaInicio, servico.Duracao);

                if (data.ToDateTime(TimeOnly.FromTimeSpan(horaInicio)) < agora)
                    continue;

                var existeConflito = agendamentosAtivos.Any(a => a.HoraInicio < horaFim && a.HoraFim > horaInicio);

                if (!existeConflito)
                    horariosDisponiveis.Add(horaInicio);
            }
        }

        return Result<List<TimeSpan>>.Ok(horariosDisponiveis.Distinct().OrderBy(h => h).ToList());
    }

    /// <summary>
    /// Regras comuns a criação e remarcação: o serviço existe e pertence ao profissional,
    /// o horário não está no passado, cabe no expediente e não conflita com outro agendamento.
    /// Em caso de sucesso, devolve a hora de término calculada pela duração do serviço.
    /// </summary>
    private async Task<Result<TimeSpan>> ValidarHorarioDisponivel(
        int idProfissional,
        int idServico,
        DateOnly data,
        TimeSpan horaInicio,
        CancellationToken ct)
    {
        var servico = await servicoRepository.ObterPorId(idServico, ct);

        if (servico is null)
            return Result<TimeSpan>.Falha("Serviço não encontrado.", TipoErro.NaoEncontrado);

        if (servico.IdProfissional != idProfissional)
            return Result<TimeSpan>.Falha("O serviço informado não pertence a este profissional.", TipoErro.RegraDeNegocio);

        var inicioAgendamento = data.ToDateTime(TimeOnly.FromTimeSpan(horaInicio));
        if (inicioAgendamento < DateTime.Now)
            return Result<TimeSpan>.Falha("Não é possível agendar em uma data/horário que já passou.", TipoErro.RegraDeNegocio);

        var horaFim = CalculaHoraFim(horaInicio, servico.Duracao);

        var dentroDoExpediente = await agendaRepository.HorarioDentroDoExpediente(
            idProfissional,
            data.DayOfWeek,
            horaInicio,
            horaFim,
            ct);

        if (!dentroDoExpediente)
            return Result<TimeSpan>.Falha("Horário fora do expediente do profissional.", TipoErro.Conflito);

        var existeConflito = await agendamentoRepository.ExisteConflitoHorario(
            idProfissional,
            data,
            horaInicio,
            horaFim,
            ct);

        if (existeConflito)
            return Result<TimeSpan>.Falha("Falha no agendamento, horário indisponível.", TipoErro.Conflito);

        return Result<TimeSpan>.Ok(horaFim);
    }

    private static bool EstaAtivo(AgendamentoEntity agendamento)
        => agendamento.IdSituacao is (int)TipoSituacao.AGENDADO or (int)TipoSituacao.CONFIRMADO;

    private static TimeSpan CalculaHoraFim(TimeSpan horaInicio, TimeSpan duracaoServico)
        => horaInicio + duracaoServico;
}
