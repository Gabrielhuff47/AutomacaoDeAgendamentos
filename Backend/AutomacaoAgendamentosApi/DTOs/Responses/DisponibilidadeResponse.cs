namespace AutomacaoAgendamentosApi.DTOs.Responses;

public class DisponibilidadeResponse
{
    public string Data { get; set; } = string.Empty;
    public List<string> Horarios { get; set; } = [];
}
