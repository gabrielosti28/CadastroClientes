using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CadastroClientes.Views.Pages
{

// Stub pages — serão implementadas nas próximas etapas

public partial class ClientesPage : Page
{
    public ClientesPage() { Content = PagePlaceholder.Criar("👥", "Clientes", "Lista, busca e edição de clientes.\nEtapa 2 do desenvolvimento."); }
}

public partial class ClienteFormPage : Page
{
    public ClienteFormPage(int clienteId = 0)
    {
        var acao = clienteId == 0 ? "Cadastro de novo cliente" : $"Edição de cliente (ID: {clienteId})";
        Content = PagePlaceholder.Criar("✏️", "Cadastro de Cliente", acao + "\nEtapa 2 do desenvolvimento.");
    }
}

public partial class ImportarLotePage : Page
{
    public ImportarLotePage() { Content = PagePlaceholder.Criar("📋", "Importar em Lote", "Importação de CSV/Excel.\nEtapa 3 do desenvolvimento."); }
}

public partial class ImportarPastasPage : Page
{
    public ImportarPastasPage() { Content = PagePlaceholder.Criar("📁", "Importar Pastas", "Importação de pastas de clientes com anexos.\nEtapa 3 do desenvolvimento."); }
}

public partial class MalaDiretaPage : Page
{
    public MalaDiretaPage() { Content = PagePlaceholder.Criar("📨", "Mala Direta", "Geração de PDFs de mala direta.\nEtapa 4 do desenvolvimento."); }
}

public partial class SmsPage : Page
{
    public SmsPage() { Content = PagePlaceholder.Criar("💬", "Enviar SMS", "Funcionalidade removida conforme solicitado."); }
}

public partial class BackupPage : Page
{
    public BackupPage() { Content = PagePlaceholder.Criar("💾", "Backup", "Backup e restauração do banco de dados.\nEtapa 4 do desenvolvimento."); }
}

/// <summary>
/// Cria um visual de placeholder para páginas ainda não implementadas.
/// </summary>
internal static class PagePlaceholder
{
    internal static UIElement Criar(string icone, string titulo, string descricao)
    {
        var stack = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };

        stack.Children.Add(new TextBlock
        {
            Text = icone,
            FontSize = 64,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 0, 0, 16)
        });

        stack.Children.Add(new TextBlock
        {
            Text = titulo,
            FontSize = 28,
            FontWeight = FontWeights.Bold,
            HorizontalAlignment = HorizontalAlignment.Center,
            Foreground = new SolidColorBrush(Color.FromRgb(26, 58, 107)),
            Margin = new Thickness(0, 0, 0, 12)
        });

        stack.Children.Add(new TextBlock
        {
            Text = descricao,
            FontSize = 16,
            HorizontalAlignment = HorizontalAlignment.Center,
            TextAlignment = TextAlignment.Center,
            Foreground = Brushes.Gray
        });

        var grid = new Grid();
        grid.Children.Add(stack);
        return grid;
    }
}
}
