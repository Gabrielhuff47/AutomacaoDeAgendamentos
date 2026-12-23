using AutomacaoAgendamentos.Domain.Shared;

namespace DefaultNamespace;

public interface IProfissionalService
{
    Task<Result<ProfissionalEntity>> CriarProfissional(ProfissionalEntity profissional, string login, string senha, CancellationToken ct = default);
    Task<Result> DeletarProfissional(int idProfissional);
}
