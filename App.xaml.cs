using System.Windows;
using CadastroClientes.Converters;
using CadastroClientes.Services;
using CadastroClientes.Views;

namespace CadastroClientes
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Registrar converters programaticamente — evita problemas de XAML parser
            Resources["BoolVis"]   = new BoolToVisibilityConverter();
            Resources["StrVis"]    = new StringToVisibilityConverter();
            Resources["InvBool"]   = new InverseBoolConverter();
            Resources["BoolColor"] = new BoolToColorConverter();

            try { ConfiguracaoPastasService.GarantirPastasExistem(); } catch { }
            try { BackupService.Instance.IniciarBackupAutomatico(); } catch { }

            var usuarioService = new UsuarioService();
            if (usuarioService.VerificarPrimeiroAcesso())
            {
                var primAcesso = new PrimeiroAcessoWindow();
                if (primAcesso.ShowDialog() != true)
                {
                    Shutdown();
                    return;
                }
            }

            var login = new LoginWindow();
            if (login.ShowDialog() != true)
            {
                Shutdown();
                return;
            }

            var main = new MainWindow();
            MainWindow = main;
            main.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                AuditLogger.RegistrarLogout();
                BackupService.Instance.PararBackupAutomatico();
            }
            catch { }

            base.OnExit(e);
        }
    }
}
