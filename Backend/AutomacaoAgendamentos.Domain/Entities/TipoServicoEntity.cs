namespace AutomacaoAgendamentos.Domain.Entities;

public class TipoServicoEntity
{
    public int IdTipoServico { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int? IdCategoriaServico { get; set; }
}
