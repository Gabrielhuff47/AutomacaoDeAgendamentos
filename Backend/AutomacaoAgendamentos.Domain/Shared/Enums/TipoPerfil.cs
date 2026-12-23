namespace AutomacaoAgendamentos.Domain.Shared.Enums;

/// <summary>
/// Perfil do usuário que acessa o sistema.
/// Gravado no banco como texto (coluna USUARIOS.PERFIL) e usado como role no token JWT.
/// </summary>
public enum TipoPerfil
{
    PROFISSIONAL = 1,
    CLIENTE = 2
}
