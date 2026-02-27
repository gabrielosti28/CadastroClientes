using Microsoft.Data.SqlClient;
using CadastroClientes.Models;

namespace CadastroClientes.Services
{

public static class AuditLogger
{
    public static void Registrar(string acao, string? descricao = null)
    {
        try
        {
            var usuario = SessaoAtual.Usuario?.Nome ?? "Sistema";
            Task.Run(() => RegistrarAsync(usuario, acao, descricao));
        }
        catch { }
    }

    public static void RegistrarLogout()
    {
        Registrar("LOGOUT", "Usuário encerrou sessão");
    }

    private static async Task RegistrarAsync(string usuario, string acao, string? descricao)
    {
        try
        {
            if (!AppSettings.ConfiguradoCorretamente) return;

            using var conn = DatabaseService.NovaConexao();
            await conn.OpenAsync();

            var ip = System.Net.Dns.GetHostName();

            using var cmd = new SqlCommand(
                "INSERT INTO AuditoriaOperacoes (Usuario, Acao, Descricao, IpMaquina) " +
                "VALUES (@Usuario, @Acao, @Descricao, @Ip)", conn);
            cmd.Parameters.AddWithValue("@Usuario", usuario);
            cmd.Parameters.AddWithValue("@Acao", acao);
            cmd.Parameters.AddWithValue("@Descricao", (object?)descricao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Ip", ip);
            await cmd.ExecuteNonQueryAsync();
        }
        catch { }
    }
}
}
