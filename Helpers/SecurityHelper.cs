using System.Security.Cryptography;
using System.Text;

namespace CadastroClientes.Helpers
{

public static class SecurityHelper
{
    // Usa PBKDF2 com SHA-256, 100.000 iterações
    private const int Iteracoes = 100_000;
    private const int TamanhoSalt = 32;
    private const int TamanhoHash = 32;

    public static string HashSenha(string senha)
    {
        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[TamanhoSalt];
        rng.GetBytes(salt);

        var hash = PBKDF2(senha, salt);

        // Salvar salt + hash juntos
        var resultado = new byte[TamanhoSalt + TamanhoHash];
        Buffer.BlockCopy(salt, 0, resultado, 0, TamanhoSalt);
        Buffer.BlockCopy(hash, 0, resultado, TamanhoSalt, TamanhoHash);

        return Convert.ToBase64String(resultado);
    }

    public static bool VerificarSenha(string senha, string hashArmazenado)
    {
        try
        {
            var bytes = Convert.FromBase64String(hashArmazenado);
            if (bytes.Length != TamanhoSalt + TamanhoHash) return false;

            var salt = new byte[TamanhoSalt];
            var hashOriginal = new byte[TamanhoHash];

            Buffer.BlockCopy(bytes, 0, salt, 0, TamanhoSalt);
            Buffer.BlockCopy(bytes, TamanhoSalt, hashOriginal, 0, TamanhoHash);

            var hashNovo = PBKDF2(senha, salt);

            // Comparação de tempo constante (evita timing attacks)
            return CryptographicOperations.FixedTimeEquals(hashOriginal, hashNovo);
        }
        catch
        {
            return false;
        }
    }

    private static byte[] PBKDF2(string senha, byte[] salt)
    {
        using var derivador = new Rfc2898DeriveBytes(
            Encoding.UTF8.GetBytes(senha),
            salt,
            Iteracoes,
            HashAlgorithmName.SHA256);
        return derivador.GetBytes(TamanhoHash);
    }

    // Migração de senhas legadas (MD5 simples do sistema antigo)
    public static string HashSenhaLegado(string senha)
    {
        using var md5 = MD5.Create();
        var bytes = Encoding.UTF8.GetBytes(senha);
        var hash = md5.ComputeHash(bytes);
        return Convert.ToHexString(hash).ToLower();
    }

    public static bool SenhaEhHashLegado(string hash)
    {
        // MD5 hex tem exatamente 32 caracteres
        return hash.Length == 32 && hash.All(c => "0123456789abcdef".Contains(c));
    }
}
}
