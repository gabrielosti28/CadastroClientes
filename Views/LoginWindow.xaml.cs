using System.Windows;
using System.Windows.Input;
using CadastroClientes.ViewModels;

namespace CadastroClientes.Views
{

public partial class LoginWindow : Window
{
    private readonly LoginViewModel _vm = new();

    public LoginWindow()
    {
        InitializeComponent();
        DataContext = _vm;

        _vm.LoginSucesso += (_, _) =>
        {
            DialogResult = true;
            Close();
        };

        _vm.AbrirConfiguracoes += (_, _) => AbrirConfiguracoes();

        TxtLogin.KeyDown += (s, e) => { if (e.Key == Key.Return) PwdSenha.Focus(); };
        PwdSenha.KeyDown += (s, e) => { if (e.Key == Key.Return) FazerLogin(); };

        Loaded += (_, _) => TxtLogin.Focus();
    }

    private void BtnEntrar_Click(object sender, RoutedEventArgs e) => FazerLogin();

    private void FazerLogin() => _vm.EntrarCommand.Execute(PwdSenha.Password);

    private void BtnConfiguracoes_Click(object sender, RoutedEventArgs e) => AbrirConfiguracoes();

    private void AbrirConfiguracoes()
    {
        var cfg = new ConfiguracoesWindow { Owner = this };
        cfg.ShowDialog();
    }
}
}
