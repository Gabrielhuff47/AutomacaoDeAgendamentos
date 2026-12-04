using AutomacaoAgendamentos.Domain.Shared.Enums;

namespace AutomacaoAgendamentos.Domain.Entities;

/// <summary>
/// Credenciais de acesso ao sistema. Todo login (profissional ou cliente) é feito por esta entidade.
/// Profissional e Cliente são "perfis" que apontam para um usuário via ID_USUARIO.
/// </summary>
public class UsuarioEntity
{
    public int IdUsuario { get; set; }
    public string Login { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public TipoPerfil Perfil { get; set; }
    public bool Ativo { get; set; } = true;

    public string UsuarioAtualizacao { get; set; } = string.Empty;
    public DateTime DataAtualizacao { get; set; }
}
