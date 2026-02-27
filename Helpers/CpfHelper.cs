namespace CadastroClientes.Helpers
{

public static class CpfHelper
{
    // Prefixo que identifica CPFs placeholder
    private const string PrefixoPlaceholder = "PLACEHOLDER_";

    /// <summary>
    /// Gera um CPF placeholder único usando GUID, garantindo unicidade entre sessões.
    /// O valor gerado NÃO é um CPF real — é apenas um identificador interno.
    /// </summary>
    public static string GerarPlaceholder()
    {
        // Usa os primeiros 11 dígitos de um GUID como base
        var guid = Guid.NewGuid().ToString("N");
        var numeros = new string(guid.Where(char.IsDigit).Take(11).ToArray());

        // Complementar com zeros se necessário
        numeros = numeros.PadRight(11, '0');

        return numeros;
    }

    /// <summary>
    /// Valida se um CPF é válido (dígitos verificadores corretos).
    /// </summary>
    public static bool CpfValido(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf)) return false;

        var numeros = new string(cpf.Where(char.IsDigit).ToArray());
        if (numeros.Length != 11) return false;

        // CPFs com todos dígitos iguais são inválidos
        if (numeros.Distinct().Count() == 1) return false;

        // Validar primeiro dígito verificador
        var soma = 0;
        for (int i = 0; i < 9; i++)
            soma += (numeros[i] - '0') * (10 - i);
        var resto = soma % 11;
        var d1 = resto < 2 ? 0 : 11 - resto;
        if (d1 != (numeros[9] - '0')) return false;

        // Validar segundo dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += (numeros[i] - '0') * (11 - i);
        resto = soma % 11;
        var d2 = resto < 2 ? 0 : 11 - resto;
        return d2 == (numeros[10] - '0');
    }

    /// <summary>
    /// Formata um CPF no padrão 000.000.000-00.
    /// </summary>
    public static string Formatar(string cpf)
    {
        var n = new string(cpf.Where(char.IsDigit).ToArray());
        if (n.Length != 11) return cpf;
        return $"{n[..3]}.{n[3..6]}.{n[6..9]}-{n[9..]}";
    }

    /// <summary>
    /// Remove máscara do CPF.
    /// </summary>
    public static string SomenteNumeros(string cpf) =>
        new string(cpf.Where(char.IsDigit).ToArray());

    /// <summary>
    /// Analisa o resultado da importação em lote (CPF incompleto vs inválido).
    /// Retorna: null se OK, mensagem de aviso se suspeito.
    /// </summary>
    public static string? AnalisarCpfImportacao(string cpf, out string cpfCorrigido)
    {
        cpfCorrigido = cpf;
        var numeros = SomenteNumeros(cpf);

        if (string.IsNullOrWhiteSpace(numeros))
        {
            cpfCorrigido = string.Empty;
            return null; // Sem CPF — vai virar placeholder
        }

        if (numeros.Length < 11)
        {
            // Completar com zeros à esquerda (comportamento do sistema legado)
            cpfCorrigido = Formatar(numeros.PadLeft(11, '0'));
            return $"CPF '{cpf}' estava incompleto e foi preenchido com zeros. Verifique manualmente.";
        }

        if (numeros.Length == 11)
        {
            cpfCorrigido = Formatar(numeros);
            if (!CpfValido(numeros))
                return $"CPF '{Formatar(numeros)}' possui dígitos verificadores inválidos. Verifique manualmente.";
            return null; // OK
        }

        // Mais de 11 dígitos
        cpfCorrigido = cpf;
        return $"CPF '{cpf}' possui formato inesperado. Verifique manualmente.";
    }
}
}
