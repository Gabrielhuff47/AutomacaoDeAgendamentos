namespace AutomacaoAgendamentosApi.DTOs.Responses;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public string Perfil { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int? IdProfissional { get; set; }
    public int? IdEstabelecimento { get; set; }
    public int? IdCliente { get; set; }
    public bool IsAdmin { get; set; }
}
