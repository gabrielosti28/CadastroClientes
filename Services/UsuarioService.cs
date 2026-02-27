using Microsoft.Data.SqlClient;
using CadastroClientes.Models;
using CadastroClientes.Helpers;

namespace CadastroClientes.Services
{

public class UsuarioService
{
    public bool VerificarPrimeiroAcesso()
    {
        if (!AppSettings.ConfiguradoCorretamente) return true;

        try
        {
            using var conn = DatabaseService.NovaConexao();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Usuarios WHERE Ativo = 1", conn);
            var count = (int)cmd.ExecuteScalar()!;
            return count == 0;
        }
        catch
        {
            return true;
        }
    }

    public async Task<Usuario?> AutenticarAsync(string login, string senha)
    {
        try
        {
            using var conn = DatabaseService.NovaConexao();
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "SELECT Id, Login, SenhaHash, Nome, Ativo, DataCriacao, UltimoAcesso " +
                "FROM Usuarios WHERE Login = @Login AND Ativo = 1", conn);
            cmd.Parameters.AddWithValue("@Login", login.Trim());

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            var usuario = new Usuario
            {
                Id = reader.GetInt32(0),
                Login = reader.GetString(1),
                SenhaHash = reader.GetString(2),
                Nome = reader.GetString(3),
                Ativo = reader.GetBoolean(4),
                DataCriacao = reader.GetDateTime(5),
                UltimoAcesso = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
            };

            reader.Close();

            // Verificar senha — suporta hash novo (PBKDF2) e legado (MD5)
            bool senhaOk;
            if (SecurityHelper.SenhaEhHashLegado(usuario.SenhaHash))
            {
                // Hash legado MD5 — verificar e migrar para PBKDF2
                var hashLegado = SecurityHelper.HashSenhaLegado(senha);
                senhaOk = string.Equals(hashLegado, usuario.SenhaHash, StringComparison.OrdinalIgnoreCase);
                if (senhaOk)
                {
                    // Migrar para hash seguro
                    var novoHash = SecurityHelper.HashSenha(senha);
                    using var cmdUpdate = new SqlCommand(
                        "UPDATE Usuarios SET SenhaHash = @Hash WHERE Id = @Id", conn);
                    cmdUpdate.Parameters.AddWithValue("@Hash", novoHash);
                    cmdUpdate.Parameters.AddWithValue("@Id", usuario.Id);
                    await cmdUpdate.ExecuteNonQueryAsync();
                    usuario.SenhaHash = novoHash;
                }
            }
            else
            {
                senhaOk = SecurityHelper.VerificarSenha(senha, usuario.SenhaHash);
            }

            if (!senhaOk) return null;

            // Atualizar último acesso
            using var cmdAcesso = new SqlCommand(
                "UPDATE Usuarios SET UltimoAcesso = GETDATE() WHERE Id = @Id", conn);
            cmdAcesso.Parameters.AddWithValue("@Id", usuario.Id);
            await cmdAcesso.ExecuteNonQueryAsync();

            return usuario;
        }
        catch
        {
            return null;
        }
    }

    public async Task CriarUsuarioAsync(string login, string senha, string nome)
    {
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        var hash = SecurityHelper.HashSenha(senha);

        using var cmd = new SqlCommand(
            "INSERT INTO Usuarios (Login, SenhaHash, Nome) VALUES (@Login, @Hash, @Nome)", conn);
        cmd.Parameters.AddWithValue("@Login", login.Trim());
        cmd.Parameters.AddWithValue("@Hash", hash);
        cmd.Parameters.AddWithValue("@Nome", nome.Trim());
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AlterarSenhaAsync(int usuarioId, string novaSenha)
    {
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        var hash = SecurityHelper.HashSenha(novaSenha);
        using var cmd = new SqlCommand(
            "UPDATE Usuarios SET SenhaHash = @Hash WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Hash", hash);
        cmd.Parameters.AddWithValue("@Id", usuarioId);
        await cmd.ExecuteNonQueryAsync();
    }
}
}
