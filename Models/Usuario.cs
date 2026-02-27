namespace CadastroClientes.Models
{

public class Usuario
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public bool Ativo { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public DateTime? UltimoAcesso { get; set; }
}

public static class SessaoAtual
{
    public static Usuario? Usuario { get; set; }
    public static bool Autenticado => Usuario != null;

    public static void Limpar()
    {
        Usuario = null;
    }
}
}
