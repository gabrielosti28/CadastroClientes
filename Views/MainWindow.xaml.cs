using System.Windows;
using CadastroClientes.Models;
using CadastroClientes.Services;
using CadastroClientes.Views.Pages;

namespace CadastroClientes.Views
{

public partial class MainWindow : Window
{
    private System.Windows.Controls.Button? _botaoAtivo;

    public MainWindow()
    {
        InitializeComponent();
        TxtUsuarioLogado.Text = SessaoAtual.Usuario?.Nome ?? "Usuário";
        IrParaDashboard();
    }

    private void AtivarBotao(System.Windows.Controls.Button botao)
    {
        if (_botaoAtivo != null)
            _botaoAtivo.Style = (Style)FindResource("SidebarBtn");
        _botaoAtivo = botao;
        botao.Style = (Style)FindResource("SidebarBtnAtivo");
    }

    private void IrParaDashboard()
    {
        AtivarBotao(BtnDashboard);
        MainFrame.Navigate(new DashboardPage());
    }

    private void BtnDashboard_Click(object sender, RoutedEventArgs e) => IrParaDashboard();

    private void BtnClientes_Click(object sender, RoutedEventArgs e)
    {
        AtivarBotao(BtnClientes);
        MainFrame.Navigate(new ClientesPage());
    }

    private void BtnNovoCliente_Click(object sender, RoutedEventArgs e)
    {
        AtivarBotao(BtnNovoCliente);
        MainFrame.Navigate(new ClienteFormPage());
    }

    private void BtnImportarLote_Click(object sender, RoutedEventArgs e)
    {
        AtivarBotao(BtnImportarLote);
        MainFrame.Navigate(new ImportarLotePage());
    }

    private void BtnImportarPastas_Click(object sender, RoutedEventArgs e)
    {
        AtivarBotao(BtnImportarPastas);
        MainFrame.Navigate(new ImportarPastasPage());
    }

    private void BtnMalaDireta_Click(object sender, RoutedEventArgs e)
    {
        AtivarBotao(BtnMalaDireta);
        MainFrame.Navigate(new MalaDiretaPage());
    }

    private void BtnBackup_Click(object sender, RoutedEventArgs e)
    {
        AtivarBotao(BtnBackup);
        MainFrame.Navigate(new BackupPage());
    }

    private void BtnConfiguracoes_Click(object sender, RoutedEventArgs e)
    {
        var cfg = new ConfiguracoesWindow { Owner = this };
        cfg.ShowDialog();
    }

    private void BtnSair_Click(object sender, RoutedEventArgs e)
    {
        var r = MessageBox.Show(
            "Deseja sair do sistema?",
            "Sair", MessageBoxButton.YesNo,
            MessageBoxImage.Question, MessageBoxResult.No);

        if (r == MessageBoxResult.Yes)
        {
            AuditLogger.Registrar("LOGOUT", "Usuário saiu pelo menu");
            SessaoAtual.Limpar();
            System.Windows.Application.Current.Shutdown();
        }
    }

    public void NavegaParaClientes() => BtnClientes_Click(this, new RoutedEventArgs());
    public void NavegaParaNovoCliente() => BtnNovoCliente_Click(this, new RoutedEventArgs());
    public void NavegaParaClienteEditar(int clienteId)
    {
        AtivarBotao(BtnClientes);
        MainFrame.Navigate(new ClienteFormPage(clienteId));
    }
}
}
