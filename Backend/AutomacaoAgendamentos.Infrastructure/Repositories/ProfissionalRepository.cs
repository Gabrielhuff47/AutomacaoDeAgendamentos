using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Infrastructure.DataContext;
using DefaultNamespace;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoAgendamentos.Infrastructure.Repositories;

public class ProfissionalRepository : IProfissionalRepository
{
    private readonly AgendaDbContext _context;

    public ProfissionalRepository(AgendaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// O usuário (profissional.Usuario) é inserido junto, no mesmo SaveChanges (mesma transação).
    /// </summary>
    public async Task<ProfissionalEntity> CriarProfissional(ProfissionalEntity profissional)
    {
        _context.PROFISSIONAL.Add(profissional);
        await _context.SaveChangesAsync();
        return profissional;
    }

    public Task<ProfissionalEntity?> ObterPorId(int id)
        => _context.PROFISSIONAL
            .Include(p => p.Usuario)
            .FirstOrDefaultAsync(p => p.IdProfissional == id);

    public Task<ProfissionalEntity?> ObterPorIdUsuario(int idUsuario, CancellationToken ct = default)
        => _context.PROFISSIONAL
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.IdUsuario == idUsuario, ct);

    public Task<bool> PossuiServicos(int idProfissional)
        => _context.SERVICO.AnyAsync(s => s.IdProfissional == idProfissional);

    /// <summary>
    /// Remove o profissional e o usuário de acesso dele.
    /// </summary>
    public async Task DeletarProfissional(ProfissionalEntity profissional)
    {
        _context.PROFISSIONAL.Remove(profissional);

        if (profissional.Usuario is not null)
            _context.USUARIO.Remove(profissional.Usuario);

        await _context.SaveChangesAsync();
    }
}
