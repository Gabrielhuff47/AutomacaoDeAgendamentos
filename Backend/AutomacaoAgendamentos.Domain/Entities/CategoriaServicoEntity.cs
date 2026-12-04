namespace AutomacaoAgendamentos.Domain.Entities;

public class CategoriaServicoEntity
{
    public int IdCategoriaServico { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int? IdProfissional { get; set; }
}
