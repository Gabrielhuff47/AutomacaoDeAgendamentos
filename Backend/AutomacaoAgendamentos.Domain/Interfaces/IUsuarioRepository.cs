using AutomacaoAgendamentos.Domain.Entities;

namespace AutomacaoAgendamentos.Domain.Interfaces;

public interface IUsuarioRepository
{
    Task<UsuarioEntity?> ObterPorLogin(string login, CancellationToken cancellationToken);
    Task<bool> LoginEmUso(string login, CancellationToken cancellationToken);
    Task Atualizar(UsuarioEntity usuario, CancellationToken cancellationToken);
}
