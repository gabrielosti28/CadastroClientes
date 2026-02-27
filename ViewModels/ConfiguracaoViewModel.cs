using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CadastroClientes.Services;

namespace CadastroClientes.ViewModels
{

public partial class ConfiguracaoViewModel : BaseViewModel
{
    [ObservableProperty] private string _servidor = string.Empty;
    [ObservableProperty] private string _banco = "projeto1";
    [ObservableProperty] private bool _autenticacaoWindows = true;
    [ObservableProperty] private string _usuario = string.Empty;
    [ObservableProperty] private string _senha = string.Empty;

    [ObservableProperty] private string _pastaBackups = string.Empty;
    [ObservableProperty] private string _pastaAnexos = string.Empty;
    [ObservableProperty] private string _pastaPDFs = string.Empty;
    [ObservableProperty] private string _pastaLogs = string.Empty;

    [ObservableProperty] private bool _testouConexao = false;
    [ObservableProperty] private bool _conexaoOk = false;

    public bool ConfiguracaoValida =>
        !string.IsNullOrWhiteSpace(Servidor) && !string.IsNullOrWhiteSpace(Banco) && TestouConexao && ConexaoOk;

    public ConfiguracaoViewModel()
    {
        var cfg = AppSettings.Config;
        Servidor = cfg.DatabaseConnection.Server;
        Banco = cfg.DatabaseConnection.Database;
        AutenticacaoWindows = cfg.DatabaseConnection.IntegratedSecurity;
        Usuario = cfg.DatabaseConnection.Usuario ?? string.Empty;
        PastaBackups = cfg.Pastas.Backups;
        PastaAnexos = cfg.Pastas.Anexos;
        PastaPDFs = cfg.Pastas.PDFs;
        PastaLogs = cfg.Pastas.Logs;
    }

    [RelayCommand]
    private async Task TestarConexaoAsync()
    {
        LimparMensagens();
        if (string.IsNullOrWhiteSpace(Servidor))
        {
            MostrarErro("Informe o nome do servidor SQL Server.");
            return;
        }

        Carregando = true;
        TestouConexao = false;
        ConexaoOk = false;

        try
        {
            SalvarEmConfig();
            var ok = await DatabaseService.TestarConexaoAsync();

            TestouConexao = true;
            ConexaoOk = ok;

            if (ok)
                MostrarSucesso("✓ Conexão estabelecida com sucesso!");
            else
                MostrarErro("✗ Não foi possível conectar. Verifique o servidor e as credenciais.");
        }
        catch (Exception ex)
        {
            TestouConexao = true;
            ConexaoOk = false;
            MostrarErro($"Erro: {ex.Message}");
        }
        finally
        {
            Carregando = false;
            OnPropertyChanged(nameof(ConfiguracaoValida));
        }
    }

    public async Task SalvarConfiguracaoAsync()
    {
        SalvarEmConfig();
        AppSettings.Salvar();
        await DatabaseService.CriarTabelasAsync();
    }

    private void SalvarEmConfig()
    {
        var cfg = AppSettings.Config;
        cfg.DatabaseConnection.Server = Servidor.Trim();
        cfg.DatabaseConnection.Database = Banco.Trim();
        cfg.DatabaseConnection.IntegratedSecurity = AutenticacaoWindows;
        cfg.DatabaseConnection.Usuario = AutenticacaoWindows ? null : Usuario.Trim();
        cfg.DatabaseConnection.Senha = AutenticacaoWindows ? null : Senha;
        cfg.Pastas.Backups = PastaBackups;
        cfg.Pastas.Anexos = PastaAnexos;
        cfg.Pastas.PDFs = PastaPDFs;
        cfg.Pastas.Logs = PastaLogs;

    }
}
}
