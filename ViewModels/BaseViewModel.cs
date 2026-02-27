using CommunityToolkit.Mvvm.ComponentModel;

namespace CadastroClientes.ViewModels
{

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _carregando;

    [ObservableProperty]
    private string _mensagemErro = string.Empty;

    [ObservableProperty]
    private string _mensagemSucesso = string.Empty;

    protected void LimparMensagens()
    {
        MensagemErro = string.Empty;
        MensagemSucesso = string.Empty;
    }

    protected void MostrarErro(string msg)
    {
        MensagemErro = msg;
        MensagemSucesso = string.Empty;
    }

    protected void MostrarSucesso(string msg)
    {
        MensagemSucesso = msg;
        MensagemErro = string.Empty;
    }

    protected static void ExecutarNaUI(Action action)
    {
        if (System.Windows.Application.Current?.Dispatcher != null)
            System.Windows.Application.Current.Dispatcher.Invoke(action);
        else
            action();
    }
}
}
