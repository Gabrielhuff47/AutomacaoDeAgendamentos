namespace AutomacaoAgendamentos.Domain.Entities;

/// <summary>
/// Cliente do estabelecimento. Pode existir sem conta (ex.: agendou pelo WhatsApp, identificado só pelo telefone)
/// ou com conta (IdUsuario preenchido), quando optou por se cadastrar na página web.
/// </summary>
public class ClienteEntity
{
    public int IdCliente { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Email { get; set; }

    public int? IdUsuario { get; set; }
    public UsuarioEntity? Usuario { get; set; }

    public string UsuarioAtualizacao { get; set; } = string.Empty;
    public DateTime DataAtualizacao { get; set; }
}
