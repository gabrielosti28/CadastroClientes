using System.IO;
using Microsoft.Data.SqlClient;

namespace CadastroClientes.Services
{

public class BackupService
{
    private static BackupService? _instance;
    public static BackupService Instance => _instance ??= new BackupService();

    private System.Timers.Timer? _timer;

    public void IniciarBackupAutomatico()
    {
        var intervalo = AppSettings.Config.Backup.IntervalHours;
        if (intervalo <= 0) return;

        _timer = new System.Timers.Timer(intervalo * 3_600_000);
        _timer.Elapsed += async (_, _) => await FazerBackupAsync();
        _timer.AutoReset = true;
        _timer.Start();
    }

    public void PararBackupAutomatico()
    {
        _timer?.Stop();
        _timer?.Dispose();
    }

    public async Task<(bool Sucesso, string Mensagem)> FazerBackupAsync()
    {
        try
        {
            var pastaBackup = AppSettings.Config.Pastas.Backups;
            if (string.IsNullOrWhiteSpace(pastaBackup))
                return (false, "Pasta de backups não configurada.");

            Directory.CreateDirectory(pastaBackup);

            var banco = AppSettings.Config.DatabaseConnection.Database;
            var dataHora = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var arquivo = Path.Combine(pastaBackup, $"{banco}_backup_{dataHora}.bak");

            using var conn = DatabaseService.NovaConexao();
            await conn.OpenAsync();

            var sql = $"BACKUP DATABASE [{banco}] TO DISK = @Arquivo WITH FORMAT, INIT";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Arquivo", arquivo);
            cmd.CommandTimeout = 300;
            await cmd.ExecuteNonQueryAsync();

            // Remover backups antigos
            LimparBackupsAntigos(pastaBackup, banco);

            AuditLogger.Registrar("BACKUP_AUTOMATICO", $"Backup salvo em: {arquivo}");
            return (true, $"Backup realizado com sucesso:\n{arquivo}");
        }
        catch (Exception ex)
        {
            return (false, $"Erro ao fazer backup: {ex.Message}");
        }
    }

    private void LimparBackupsAntigos(string pasta, string banco)
    {
        try
        {
            var max = AppSettings.Config.Backup.MaxBackupsToKeep;
            var arquivos = Directory.GetFiles(pasta, $"{banco}_backup_*.bak")
                .OrderByDescending(f => f)
                .Skip(max)
                .ToList();

            foreach (var arquivo in arquivos)
                File.Delete(arquivo);
        }
        catch { }
    }
}
}
