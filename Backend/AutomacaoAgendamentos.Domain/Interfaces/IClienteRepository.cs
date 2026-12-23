using AutomacaoAgendamentos.Domain.Entities;

namespace AutomacaoAgendamentos.Domain.Interfaces;

public interface IClienteRepository
{
    Task<ClienteEntity> CriarCliente(ClienteEntity cliente, CancellationToken cancellationToken);
    Task<ClienteEntity?> ObterPorTelefone(string telefone, CancellationToken cancellationToken);
    Task<ClienteEntity?> ObterPorIdUsuario(int idUsuario, CancellationToken cancellationToken);
    Task AtualizarCliente(ClienteEntity cliente, CancellationToken cancellationToken);
}
