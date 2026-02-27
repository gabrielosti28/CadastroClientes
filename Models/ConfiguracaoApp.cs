namespace CadastroClientes.Models
{

public class ConfiguracaoApp
{
    public DatabaseConfig DatabaseConnection { get; set; } = new();
    public PastasConfig Pastas { get; set; } = new();
    public BackupConfig Backup { get; set; } = new();

    public string GerarConnectionString()
    {
        if (DatabaseConnection.IntegratedSecurity)
        {
            return $"Server={DatabaseConnection.Server};Database={DatabaseConnection.Database};" +
                   $"Integrated Security=True;TrustServerCertificate={DatabaseConnection.TrustServerCertificate};";
        }
        else
        {
            return $"Server={DatabaseConnection.Server};Database={DatabaseConnection.Database};" +
                   $"User Id={DatabaseConnection.Usuario};Password={DatabaseConnection.Senha};" +
                   $"TrustServerCertificate={DatabaseConnection.TrustServerCertificate};";
        }
    }
}

public class DatabaseConfig
{
    public string Server { get; set; } = string.Empty;
    public string Database { get; set; } = "projeto1";
    public bool IntegratedSecurity { get; set; } = true;
    public bool TrustServerCertificate { get; set; } = true;
    public string? Usuario { get; set; }
    public string? Senha { get; set; }
}

public class PastasConfig
{
    public string Backups { get; set; } = string.Empty;
    public string Anexos { get; set; } = string.Empty;
    public string Templates { get; set; } = string.Empty;
    public string PDFs { get; set; } = string.Empty;
    public string Logs { get; set; } = string.Empty;
}

public class BackupConfig
{
    public int IntervalHours { get; set; } = 24;
    public int MaxBackupsToKeep { get; set; } = 15;
}
}
