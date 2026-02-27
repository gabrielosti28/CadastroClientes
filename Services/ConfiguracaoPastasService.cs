using System.IO;

namespace CadastroClientes.Services
{

public static class ConfiguracaoPastasService
{
    public static void GarantirPastasExistem()
    {
        var pastas = AppSettings.Config.Pastas;

        var lista = new[]
        {
            pastas.Backups, pastas.Anexos, pastas.Templates,
            pastas.PDFs, pastas.Logs
        };

        foreach (var pasta in lista)
        {
            if (!string.IsNullOrWhiteSpace(pasta))
            {
                try { Directory.CreateDirectory(pasta); }
                catch { }
            }
        }
    }

    public static string ObterPastaAnexosCliente(string nomeCliente)
    {
        var base_ = AppSettings.Config.Pastas.Anexos;
        if (string.IsNullOrWhiteSpace(base_)) return string.Empty;

        var nomeLimpo = string.Join("_",
            nomeCliente.Split(Path.GetInvalidFileNameChars()));

        return Path.Combine(base_, nomeLimpo);
    }
}
}
