using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Domain.Shared;
using AutomacaoAgendamentos.Domain.Shared.Enums;
using DefaultNamespace;

namespace AutomacaoAgendamentos.Service.Services;

public class ProfissionalService : IProfissionalService
{
    private readonly IProfissionalRepository _profissionalRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ISenhaHasher _senhaHasher;

    public ProfissionalService(
        IProfissionalRepository profissionalRepository,
        IUsuarioRepository usuarioRepository,
        ISenhaHasher senhaHasher)
    {
        _profissionalRepository = profissionalRepository;
        _usuarioRepository = usuarioRepository;
        _senhaHasher = senhaHasher;
    }

    /// <summary>
    /// Cria o profissional e o usuário de acesso dele na mesma transação.
    /// </summary>
    public async Task<Result<ProfissionalEntity>> CriarProfissional(ProfissionalEntity profissional, string login, string senha, CancellationToken ct = default)
    {
        login = login.Trim();

        if (await _usuarioRepository.LoginEmUso(login, ct))
            return Result<ProfissionalEntity>.Falha("Este login já está em uso.", TipoErro.Conflito);

        profissional.UsuarioAtualizacao = "SISTEMA";
        profissional.Usuario = new UsuarioEntity
        {
            Login = login,
            SenhaHash = _senhaHasher.GerarHash(senha),
            Perfil = TipoPerfil.PROFISSIONAL,
            Ativo = true,
            UsuarioAtualizacao = "SISTEMA"
        };

        var profissionalCriado = await _profissionalRepository.CriarProfissional(profissional);
        return Result<ProfissionalEntity>.Ok(profissionalCriado);
    }

    public async Task<Result> DeletarProfissional(int idProfissional)
    {
        var profissional = await _profissionalRepository.ObterPorId(idProfissional);

        if (profissional is null)
            return Result.Falha("Profissional não encontrado.", TipoErro.NaoEncontrado);

        if (await _profissionalRepository.PossuiServicos(idProfissional))
            return Result.Falha(
                "Não é possível excluir o profissional, pois ele possui serviços cadastrados.",
                TipoErro.Conflito);

        await _profissionalRepository.DeletarProfissional(profissional);
        return Result.Ok();
    }
}
