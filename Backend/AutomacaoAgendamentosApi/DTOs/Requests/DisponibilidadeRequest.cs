namespace AutomacaoAgendamentosApi.DTOs.Requests;

public class DisponibilidadeRequest
{
    public int IdProfissional { get; set; }
    public int IdServico { get; set; }
    public string Data { get; set; } = string.Empty;
}
