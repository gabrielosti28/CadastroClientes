using System.Windows;
using CadastroClientes.Services;
using CadastroClientes.ViewModels;
using Microsoft.Win32;

namespace CadastroClientes.Views
{

public partial class ConfiguracoesWindow : Window
{
    private readonly ConfiguracaoViewModel _vm = new();

    public ConfiguracoesWindow()
    {
        InitializeComponent();
        DataContext = _vm;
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

    private void BtnBackups_Click(object sender, RoutedEventArgs e)
    { var p = SelecionarPasta(); if (p != null) _vm.PastaBackups = p; }

    private void BtnAnexos_Click(object sender, RoutedEventArgs e)
    { var p = SelecionarPasta(); if (p != null) _vm.PastaAnexos = p; }

    private void BtnPDFs_Click(object sender, RoutedEventArgs e)
    { var p = SelecionarPasta(); if (p != null) _vm.PastaPDFs = p; }

    private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.SalvarConfiguracaoAsync();
            MessageBox.Show("Configurações salvas com sucesso!",
                "Salvo", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao salvar: {ex.Message}",
                "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnCancelar_Click(object sender, RoutedEventArgs e) => Close();
}
}
