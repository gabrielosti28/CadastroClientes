using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CadastroClientes.Models;
using CadastroClientes.Services;

namespace CadastroClientes.ViewModels
{

public partial class LoginViewModel : BaseViewModel
{
    private readonly UsuarioService _usuarioService = new();

    [ObservableProperty] private string _login = string.Empty;
    [ObservableProperty] private bool _loginOk = false;

    public event EventHandler? LoginSucesso;
    public event EventHandler? AbrirConfiguracoes;

    [RelayCommand]
    private async Task EntrarAsync(string senha)
    {
        LimparMensagens();

        if (string.IsNullOrWhiteSpace(Login))
        {
            MostrarErro("Informe o login.");
            return;
        }
        if (string.IsNullOrWhiteSpace(senha))
        {
            MostrarErro("Informe a senha.");
            return;
        }

        if (!AppSettings.ConfiguradoCorretamente)
        {
            MostrarErro("O sistema ainda não foi configurado. Clique em 'Configurações'.");
            return;
        }

        Carregando = true;
        try
        {
            var usuario = await _usuarioService.AutenticarAsync(Login, senha);

            if (usuario != null)
            {
                SessaoAtual.Usuario = usuario;
                AuditLogger.Registrar("LOGIN", $"Usuário {usuario.Nome} entrou no sistema");
                LoginSucesso?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MostrarErro("Login ou senha incorretos. Tente novamente.");
            }
        }
        catch (Exception ex)
        {
            MostrarErro($"Erro ao conectar: {ex.Message}");
        }
        finally
        {
            Carregando = false;
        }
    }

    [RelayCommand]
    private void AbrirConfiguracoesCmd()
    {
        AbrirConfiguracoes?.Invoke(this, EventArgs.Empty);
    }
}
}
