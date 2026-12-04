using AutomacaoAgendamentos.Domain.Entities;
using AutomacaoAgendamentos.Domain.Interfaces;
using AutomacaoAgendamentos.Domain.Shared;
using AutomacaoAgendamentos.Domain.Shared.Enums;
using AutomacaoAgendamentos.Service.Interfaces;

namespace AutomacaoAgendamentos.Service.Services;

public class ClienteService(
    IClienteRepository clienteRepository,
    IUsuarioRepository usuarioRepository,
    ISenhaHasher senhaHasher) : IClienteService
{
    /// <summary>
    /// Cria a conta (login) de um cliente.
    /// Se o telefone já existir (cliente que agendou antes pelo WhatsApp, sem conta),
    /// a conta é vinculada a esse cadastro, mantendo o histórico de agendamentos.
    /// Se não existir, o cliente é criado junto com a conta.
    /// </summary>
    public async Task<Result<ClienteEntity>> CadastrarConta(ClienteEntity dadosCliente, string login, string senha, CancellationToken ct = default)
    {
        login = login.Trim();
        var telefone = ApenasDigitos(dadosCliente.Telefone);

        if (await usuarioRepository.LoginEmUso(login, ct))
            return Result<ClienteEntity>.Falha("Este login já está em uso.", TipoErro.Conflito);

        var usuario = new UsuarioEntity
        {
            Login = login,
            SenhaHash = senhaHasher.GerarHash(senha),
            Perfil = TipoPerfil.CLIENTE,
            Ativo = true,
            UsuarioAtualizacao = "SISTEMA"
        };

        var clienteExistente = await clienteRepository.ObterPorTelefone(telefone, ct);

        if (clienteExistente is not null)
        {
            if (clienteExistente.IdUsuario is not null)
                return Result<ClienteEntity>.Falha("Já existe uma conta cadastrada para este telefone.", TipoErro.Conflito);

            clienteExistente.Nome = dadosCliente.Nome;
            clienteExistente.Cpf = dadosCliente.Cpf;
            clienteExistente.Email = dadosCliente.Email;
            clienteExistente.Usuario = usuario;
            clienteExistente.UsuarioAtualizacao = "SISTEMA";
            clienteExistente.DataAtualizacao = DateTime.Now;

            await clienteRepository.AtualizarCliente(clienteExistente, ct);
            return Result<ClienteEntity>.Ok(clienteExistente);
        }

        dadosCliente.Telefone = telefone;
        dadosCliente.Usuario = usuario;
        dadosCliente.UsuarioAtualizacao = "SISTEMA";

        var clienteCriado = await clienteRepository.CriarCliente(dadosCliente, ct);
        return Result<ClienteEntity>.Ok(clienteCriado);
    }

    // O WhatsApp identifica o cliente pelo número só com dígitos; padronizamos igual.
    private static string ApenasDigitos(string valor)
        => new(valor.Where(char.IsDigit).ToArray());
}
