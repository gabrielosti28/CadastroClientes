using System.IO;
using CadastroClientes.Models;
using Newtonsoft.Json;

namespace CadastroClientes.Services
{

public static class AppSettings
{
    private static readonly string ArquivoConfig = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

    private static ConfiguracaoApp? _config;

    public static ConfiguracaoApp Config
    {
        get
        {
            if (_config == null) Carregar();
            return _config!;
        }
    }

    public static void Carregar()
    {
        if (File.Exists(ArquivoConfig))
        {
            var json = File.ReadAllText(ArquivoConfig);
            _config = JsonConvert.DeserializeObject<ConfiguracaoApp>(json) ?? new ConfiguracaoApp();
        }
        else
        {
            _config = new ConfiguracaoApp();
        }
    }

    public static void Salvar()
    {
        var json = JsonConvert.SerializeObject(_config, Formatting.Indented);
        File.WriteAllText(ArquivoConfig, json);
    }

    public static string ConnectionString => Config.GerarConnectionString();

    public static bool ConfiguradoCorretamente =>
        !string.IsNullOrWhiteSpace(Config.DatabaseConnection.Server);
}
}
