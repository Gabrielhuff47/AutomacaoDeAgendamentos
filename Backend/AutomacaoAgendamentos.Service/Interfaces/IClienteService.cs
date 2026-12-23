using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Shared;

namespace AutomacaoAgendamentos.Service.Interfaces;

public interface IClienteService
{
    Task<Result<ClienteEntity>> CadastrarConta(ClienteEntity dadosCliente, string login, string senha, CancellationToken ct = default);
}
