using AutomacaoAgendamentos.Domain.Shared.Enums;

namespace AutomacaoAgendamentosApi.Security;

/// <summary>
/// Roles gravadas no token JWT e usadas nos endpoints com Roles(...).
/// </summary>
public static class Perfis
{
    public const string Profissional = nameof(TipoPerfil.PROFISSIONAL);
    public const string Cliente = nameof(TipoPerfil.CLIENTE);

    // Profissional com IS_ADMIN = 1 recebe também esta role.
    public const string Admin = "ADMIN";
}

/// <summary>
/// Nomes das claims próprias do sistema que vão dentro do token.
/// </summary>
public static class ClaimsDoSistema
{
    public const string IdUsuario = "IdUsuario";
    public const string IdProfissional = "IdProfissional";
    public const string IdEstabelecimento = "IdEstabelecimento";
    public const string IdCliente = "IdCliente";
    public const string Nome = "Nome";
}
