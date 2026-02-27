using System.Windows;
using System.Windows.Controls;
using CadastroClientes.Models;
using CadastroClientes.Services;

namespace CadastroClientes.Views.Pages
{

public partial class DashboardPage : Page
{
    private readonly ClienteService _svc = new();

    public DashboardPage()
    {
        InitializeComponent();
        Loaded += async (_, _) => await CarregarAsync();
    }

    private async Task CarregarAsync()
    {
        // Saudação
        var hora = DateTime.Now.Hour;
        var saudacao = hora < 12 ? "Bom dia" : hora < 18 ? "Boa tarde" : "Boa noite";
        var nome = SessaoAtual.Usuario?.Nome.Split(' ')[0] ?? "Usuário";
        TxtSaudacao.Text = $"{saudacao}, {nome}!";
        TxtData.Text = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy",
            new System.Globalization.CultureInfo("pt-BR"));

        TxtTituloAniv.Text =
            $"Aniversariantes — {DateTime.Now.ToString("MMMM", new System.Globalization.CultureInfo("pt-BR"))}";

        try
        {
            // Estatísticas
            var (total, hoje, semana) = await _svc.ObterEstatisticasAsync();
            TxtTotalClientes.Text = total.ToString("N0");
            TxtCadastradosHoje.Text = hoje.ToString("N0");
            TxtAniversariantes.Text = semana.ToString("N0");

            // Aniversariantes do mês
            var aniv = await _svc.ObterAniversariantesMesAsync(DateTime.Now.Month);
            if (aniv.Count > 0)
            {
                ListAniversariantes.ItemsSource = aniv;
                TxtSemAniversariantes.Visibility = Visibility.Collapsed;
            }
            else
            {
                ListAniversariantes.Visibility = Visibility.Collapsed;
                TxtSemAniversariantes.Visibility = Visibility.Visible;
            }
        }
        catch (Exception ex)
        {
            TxtTotalClientes.Text = "—";
            TxtCadastradosHoje.Text = "—";
            TxtAniversariantes.Text = "—";
            TxtSemAniversariantes.Text = $"Erro ao carregar dados: {ex.Message}";
            TxtSemAniversariantes.Visibility = Visibility.Visible;
        }
    }

    private void BtnNovoCliente_Click(object sender, RoutedEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow main)
            main.NavegaParaNovoCliente();
    }

    private void BtnBuscarCliente_Click(object sender, RoutedEventArgs e)
    {
        if (Window.GetWindow(this) is MainWindow main)
            main.NavegaParaClientes();
    }

    private async void BtnBackup_Click(object sender, RoutedEventArgs e)
    {
        var (ok, msg) = await BackupService.Instance.FazerBackupAsync();
        MessageBox.Show(msg, ok ? "Backup" : "Erro",
            MessageBoxButton.OK,
            ok ? MessageBoxImage.Information : MessageBoxImage.Error);
    }
}
}
