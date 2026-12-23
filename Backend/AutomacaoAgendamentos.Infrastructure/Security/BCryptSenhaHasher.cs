using AutomacaoAgendamentos.Domain.Interfaces;

namespace AutomacaoAgendamentos.Infrastructure.Security;

/// <summary>
/// Hash de senha com BCrypt. O BCrypt gera um "salt" aleatório por senha e o embute no próprio hash,
/// então duas senhas iguais geram hashes diferentes e não é preciso guardar o salt separadamente.
/// </summary>
public class BCryptSenhaHasher : ISenhaHasher
{
    private const int FatorDeCusto = 11;

    public string GerarHash(string senha)
        => BCrypt.Net.BCrypt.HashPassword(senha, FatorDeCusto);

    public bool Verificar(string senha, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(senha, hash);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }

    // Hashes BCrypt têm 60 caracteres e começam com $2a$, $2b$ ou $2y$.
    public bool EhHash(string valorArmazenado)
        => valorArmazenado.Length == 60 &&
           (valorArmazenado.StartsWith("$2a$") ||
            valorArmazenado.StartsWith("$2b$") ||
            valorArmazenado.StartsWith("$2y$"));
}
