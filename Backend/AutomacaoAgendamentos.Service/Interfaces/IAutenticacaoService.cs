using AutomacaoAgendamentos.Domain.Shared;
using AutomacaoAgendamentos.Service.Models;

namespace AutomacaoAgendamentos.Service.Interfaces;

public interface IAutenticacaoService
{
    Task<Result<UsuarioAutenticado>> Autenticar(string login, string senha, CancellationToken ct = default);
}
