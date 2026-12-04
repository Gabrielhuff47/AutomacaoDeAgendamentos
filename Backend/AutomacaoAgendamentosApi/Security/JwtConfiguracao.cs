namespace AutomacaoAgendamentosApi.Security;

/// <summary>
/// Lido da seção "Jwt" do appsettings.json.
/// Em produção a chave não deve ficar no appsettings (usar variável de ambiente ou user-secrets).
/// </summary>
public class JwtConfiguracao
{
    public string ChaveAssinatura { get; set; } = string.Empty;
    public int ExpiracaoHoras { get; set; } = 8;
}
