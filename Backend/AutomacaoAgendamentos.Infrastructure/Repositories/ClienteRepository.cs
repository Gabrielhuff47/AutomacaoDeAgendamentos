using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoAgendamentos.Infrastructure.Repositories;

public class ClienteRepository(AgendaDbContext context) : IClienteRepository
{
    /// <summary>
    /// Se cliente.Usuario estiver preenchido, o usuário é inserido junto, no mesmo SaveChanges (mesma transação).
    /// </summary>
    public async Task<ClienteEntity> CriarCliente(ClienteEntity cliente, CancellationToken ct = default)
    {
        context.CLIENTE.Add(cliente);
        await context.SaveChangesAsync(ct);
        return cliente;
    }

    public Task<ClienteEntity?> ObterPorTelefone(string telefone, CancellationToken ct = default)
        => context.CLIENTE
            .Include(c => c.Usuario)
            .FirstOrDefaultAsync(c => c.Telefone == telefone, ct);

    public Task<ClienteEntity?> ObterPorIdUsuario(int idUsuario, CancellationToken ct = default)
        => context.CLIENTE
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdUsuario == idUsuario, ct);

    public async Task AtualizarCliente(ClienteEntity cliente, CancellationToken ct = default)
    {
        context.CLIENTE.Update(cliente);
        await context.SaveChangesAsync(ct);
    }
}
