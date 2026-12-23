using AutomacaoAgendamentos.Domain.Shared.Enums;

namespace AutomacaoAgendamentos.Service.Models;

/// <summary>
/// Dados do usuário que acabou de fazer login. A API usa isso para montar o token JWT.
/// IdProfissional/IdEstabelecimento só vêm preenchidos para profissionais; IdCliente só para clientes.
/// </summary>
public record UsuarioAutenticado(
    int IdUsuario,
    string Login,
    TipoPerfil Perfil,
    string Nome,
    int? IdProfissional,
    int? IdEstabelecimento,
    int? IdCliente,
    bool IsAdmin);
