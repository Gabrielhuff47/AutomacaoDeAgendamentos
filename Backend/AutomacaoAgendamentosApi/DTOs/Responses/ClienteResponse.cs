namespace AutomacaoAgendamentosApi.DTOs.Responses;

public class ClienteResponse
{
    public int IdCliente { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public string? Login { get; set; }
}
