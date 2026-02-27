namespace CadastroClientes.Models
{

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public bool CpfPlaceholder { get; set; } = false;
    public string? Rg { get; set; }
    public DateTime? DataNascimento { get; set; }
    public string? Telefone { get; set; }
    public string? Celular { get; set; }
    public string? Email { get; set; }
    public string? Endereco { get; set; }
    public string? Numero { get; set; }
    public string? Complemento { get; set; }
    public string? Bairro { get; set; }
    public string? Cidade { get; set; }
    public string? Estado { get; set; }
    public string? Cep { get; set; }
    public string? Observacoes { get; set; }
    public string? PastaAnexos { get; set; }
    public DateTime DataCadastro { get; set; } = DateTime.Now;
    public DateTime? DataAtualizacao { get; set; }

    // CPF sem máscara para comparações
    public string CpfSomenteNumeros =>
        string.IsNullOrWhiteSpace(Cpf) ? string.Empty :
        new string(Cpf.Where(char.IsDigit).ToArray());

    // Exibição amigável
    public string NomeExibicao => Nome;
    public string CpfExibicao => CpfPlaceholder ? "(CPF pendente)" : (Cpf ?? "");
    public int? IdadeAnos => DataNascimento.HasValue
        ? CalcularIdade(DataNascimento.Value)
        : null;

    private static int CalcularIdade(DateTime nascimento)
    {
        var hoje = DateTime.Today;
        var idade = hoje.Year - nascimento.Year;
        if (nascimento.Date > hoje.AddYears(-idade)) idade--;
        return idade;
    }
}
}
