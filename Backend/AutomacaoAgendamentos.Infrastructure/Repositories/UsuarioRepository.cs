using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoAgendamentos.Infrastructure.Repositories;

public class UsuarioRepository(AgendaDbContext context) : IUsuarioRepository
{
    public Task<UsuarioEntity?> ObterPorLogin(string login, CancellationToken ct = default)
        => context.USUARIO.FirstOrDefaultAsync(u => u.Login == login, ct);

    public Task<bool> LoginEmUso(string login, CancellationToken ct = default)
        => context.USUARIO.AnyAsync(u => u.Login == login, ct);

    public async Task Atualizar(UsuarioEntity usuario, CancellationToken ct = default)
    {
        context.USUARIO.Update(usuario);
        await context.SaveChangesAsync(ct);
    }
}
