using System.Windows;
using CadastroClientes.Services;
using CadastroClientes.ViewModels;
using Microsoft.Win32;

namespace CadastroClientes.Views
{

public partial class PrimeiroAcessoWindow : Window
{
    private readonly ConfiguracaoViewModel _vm = new();

    public PrimeiroAcessoWindow()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    private void BtnPastaBackups_Click(object sender, RoutedEventArgs e)
    {
        var pasta = SelecionarPasta();
        if (pasta != null) _vm.PastaBackups = pasta;
    }

    private void BtnPastaAnexos_Click(object sender, RoutedEventArgs e)
    {
        var pasta = SelecionarPasta();
        if (pasta != null) _vm.PastaAnexos = pasta;
    }

    private void BtnPastaPDFs_Click(object sender, RoutedEventArgs e)
    {
        var pasta = SelecionarPasta();
        if (pasta != null) _vm.PastaPDFs = pasta;
    }

    private string? SelecionarPasta()
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Selecione a pasta",
            Multiselect = false
        };
        return dialog.ShowDialog(this) == true ? dialog.FolderName : null;
    }

    private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
    {
        TxtErroAdmin.Visibility = Visibility.Collapsed;

        if (!_vm.ConexaoOk)
        {
            MessageBox.Show(
                "Teste a conexão com o banco de dados antes de continuar.",
                "Atenção", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var login = TxtAdminLogin.Text.Trim();
        var nome = TxtAdminNome.Text.Trim();
        var senha = PwdAdmin.Password;
        var confirmar = PwdAdminConfirmar.Password;

        if (string.IsNullOrWhiteSpace(login))
        { MostrarErroAdmin("Informe o login do administrador."); return; }

        if (string.IsNullOrWhiteSpace(nome))
        { MostrarErroAdmin("Informe o nome do administrador."); return; }

        if (senha.Length < 6)
        { MostrarErroAdmin("A senha deve ter pelo menos 6 caracteres."); return; }

        if (senha != confirmar)
        { MostrarErroAdmin("As senhas não conferem."); return; }

        try
        {
            await _vm.SalvarConfiguracaoAsync();
            var usuarioSvc = new UsuarioService();
            await usuarioSvc.CriarUsuarioAsync(login, senha, nome);

            MessageBox.Show(
                "✓ Sistema configurado com sucesso!\n\nFaça login para começar.",
                "Configuração Concluída", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao salvar configurações:\n{ex.Message}",
                "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void MostrarErroAdmin(string msg)
    {
        TxtErroAdmin.Text = msg;
        TxtErroAdmin.Visibility = Visibility.Visible;
    }
}
}
