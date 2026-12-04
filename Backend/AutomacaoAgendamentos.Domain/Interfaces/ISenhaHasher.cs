namespace AutomacaoAgendamentos.Domain.Interfaces;

/// <summary>
/// Abstração para gerar e verificar hashes de senha.
/// A implementação (BCrypt) fica na camada de infraestrutura.
/// </summary>
public interface ISenhaHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hash);

    /// <summary>
    /// Indica se o valor armazenado já é um hash válido.
    /// Usado para migrar senhas antigas, que estavam gravadas em texto puro.
    /// </summary>
    bool EhHash(string valorArmazenado);
}
