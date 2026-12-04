using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Domain.Shared;
using AutomacaoAgendamentos.Domain.Shared.Enums;
using AutomacaoAgendamentos.Service.Interfaces;
using AutomacaoAgendamentos.Service.Models;

namespace AutomacaoAgendamentos.Service.Services;

public class AutenticacaoService(
    IUsuarioRepository usuarioRepository,
    IProfissionalRepository profissionalRepository,
    IClienteRepository clienteRepository,
    ISenhaHasher senhaHasher) : IAutenticacaoService
{
    // Mesma mensagem para "usuário não existe" e "senha errada",
    // para não revelar quais logins estão cadastrados.
    private const string CredenciaisInvalidas = "Usuário ou senha inválidos.";

    public async Task<Result<UsuarioAutenticado>> Autenticar(string login, string senha, CancellationToken ct = default)
    {
        var usuario = await usuarioRepository.ObterPorLogin(login.Trim(), ct);

        if (usuario is null || !usuario.Ativo)
            return Result<UsuarioAutenticado>.Falha(CredenciaisInvalidas, TipoErro.NaoAutenticado);

        if (!await SenhaConfere(usuario, senha, ct))
            return Result<UsuarioAutenticado>.Falha(CredenciaisInvalidas, TipoErro.NaoAutenticado);

        return usuario.Perfil switch
        {
            TipoPerfil.PROFISSIONAL => await MontarProfissional(usuario, ct),
            TipoPerfil.CLIENTE => await MontarCliente(usuario, ct),
            _ => Result<UsuarioAutenticado>.Falha("Perfil de usuário inválido.", TipoErro.NaoAutenticado)
        };
    }

    /// <summary>
    /// Verifica a senha. Se o valor gravado ainda for uma senha antiga em texto puro
    /// (cadastrada antes da tabela USUARIOS existir), compara direto e, se conferir,
    /// substitui por um hash. Assim as senhas antigas são migradas no primeiro login.
    /// </summary>
    private async Task<bool> SenhaConfere(UsuarioEntity usuario, string senha, CancellationToken ct)
    {
        if (senhaHasher.EhHash(usuario.SenhaHash))
            return senhaHasher.Verificar(senha, usuario.SenhaHash);

        if (usuario.SenhaHash != senha)
            return false;

        usuario.SenhaHash = senhaHasher.GerarHash(senha);
        usuario.UsuarioAtualizacao = "SISTEMA";
        usuario.DataAtualizacao = DateTime.Now;
        await usuarioRepository.Atualizar(usuario, ct);
        return true;
    }

    private async Task<Result<UsuarioAutenticado>> MontarProfissional(UsuarioEntity usuario, CancellationToken ct)
    {
        var profissional = await profissionalRepository.ObterPorIdUsuario(usuario.IdUsuario, ct);

        if (profissional is null)
            return Result<UsuarioAutenticado>.Falha("Usuário sem profissional vinculado.", TipoErro.NaoAutenticado);

        return Result<UsuarioAutenticado>.Ok(new UsuarioAutenticado(
            usuario.IdUsuario,
            usuario.Login,
            usuario.Perfil,
            profissional.Nome,
            IdProfissional: profissional.IdProfissional,
            IdEstabelecimento: profissional.IdEstabelecimento,
            IdCliente: null,
            IsAdmin: profissional.IsAdmin));
    }

    private async Task<Result<UsuarioAutenticado>> MontarCliente(UsuarioEntity usuario, CancellationToken ct)
    {
        var cliente = await clienteRepository.ObterPorIdUsuario(usuario.IdUsuario, ct);

        if (cliente is null)
            return Result<UsuarioAutenticado>.Falha("Usuário sem cliente vinculado.", TipoErro.NaoAutenticado);

        return Result<UsuarioAutenticado>.Ok(new UsuarioAutenticado(
            usuario.IdUsuario,
            usuario.Login,
            usuario.Perfil,
            cliente.Nome,
            IdProfissional: null,
            IdEstabelecimento: null,
            IdCliente: cliente.IdCliente,
            IsAdmin: false));
    }
}
