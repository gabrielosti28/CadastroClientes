using Microsoft.Data.SqlClient;
using CadastroClientes.Models;
using CadastroClientes.Helpers;

namespace CadastroClientes.Services
{

public class ClienteService
{
    public async Task<List<Cliente>> BuscarAsync(string? busca = null, string? tipoBusca = null)
    {
        var clientes = new List<Cliente>();

        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        var where = "WHERE 1=1";
        if (!string.IsNullOrWhiteSpace(busca))
        {
            if (tipoBusca == "cpf")
                where += " AND REPLACE(REPLACE(Cpf, '.', ''), '-', '') LIKE @Busca";
            else // padrão: nome OU cpf
                where += " AND (Nome LIKE @Busca OR REPLACE(REPLACE(Cpf, '.', ''), '-', '') LIKE @Busca2)";
        }

        var sql = $@"
            SELECT Id, Nome, Cpf, CpfPlaceholder, Rg, DataNascimento,
                   Telefone, Celular, Email, Endereco, Numero, Complemento,
                   Bairro, Cidade, Estado, Cep, Observacoes, PastaAnexos,
                   DataCadastro, DataAtualizacao
            FROM Clientes {where}
            ORDER BY Nome";

        using var cmd = new SqlCommand(sql, conn);
        if (!string.IsNullOrWhiteSpace(busca))
        {
            cmd.Parameters.AddWithValue("@Busca", $"%{busca.Trim()}%");
            if (tipoBusca != "cpf")
                cmd.Parameters.AddWithValue("@Busca2",
                    $"%{CpfHelper.SomenteNumeros(busca.Trim())}%");
        }

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            clientes.Add(MapearCliente(reader));

        return clientes;
    }

    public async Task<Cliente?> ObterPorIdAsync(int id)
    {
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT Id, Nome, Cpf, CpfPlaceholder, Rg, DataNascimento, Telefone, Celular, " +
            "Email, Endereco, Numero, Complemento, Bairro, Cidade, Estado, Cep, " +
            "Observacoes, PastaAnexos, DataCadastro, DataAtualizacao " +
            "FROM Clientes WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return MapearCliente(reader);

        return null;
    }

    public async Task<int> SalvarAsync(Cliente c)
    {
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        if (c.Id == 0)
        {
            var sql = @"
                INSERT INTO Clientes
                    (Nome, Cpf, CpfPlaceholder, Rg, DataNascimento, Telefone, Celular,
                     Email, Endereco, Numero, Complemento, Bairro, Cidade, Estado,
                     Cep, Observacoes, PastaAnexos)
                VALUES
                    (@Nome, @Cpf, @CpfPh, @Rg, @Dn, @Tel, @Cel,
                     @Email, @End, @Num, @Comp, @Bairro, @Cidade, @Estado,
                     @Cep, @Obs, @Pasta);
                SELECT SCOPE_IDENTITY();";

            using var cmd = new SqlCommand(sql, conn);
            AdicionarParametros(cmd, c);
            var id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            AuditLogger.Registrar("CLIENTE_INCLUIDO", $"Cliente '{c.Nome}' (ID: {id}) incluído");
            return id;
        }
        else
        {
            var sql = @"
                UPDATE Clientes SET
                    Nome=@Nome, Cpf=@Cpf, CpfPlaceholder=@CpfPh, Rg=@Rg,
                    DataNascimento=@Dn, Telefone=@Tel, Celular=@Cel, Email=@Email,
                    Endereco=@End, Numero=@Num, Complemento=@Comp, Bairro=@Bairro,
                    Cidade=@Cidade, Estado=@Estado, Cep=@Cep, Observacoes=@Obs,
                    PastaAnexos=@Pasta, DataAtualizacao=GETDATE()
                WHERE Id=@Id";

            using var cmd = new SqlCommand(sql, conn);
            AdicionarParametros(cmd, c);
            cmd.Parameters.AddWithValue("@Id", c.Id);
            await cmd.ExecuteNonQueryAsync();
            AuditLogger.Registrar("CLIENTE_ATUALIZADO", $"Cliente '{c.Nome}' (ID: {c.Id}) atualizado");
            return c.Id;
        }
    }

    public async Task ExcluirAsync(int id, string nome)
    {
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        using var cmd = new SqlCommand("DELETE FROM Clientes WHERE Id = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await cmd.ExecuteNonQueryAsync();

        AuditLogger.Registrar("CLIENTE_EXCLUIDO", $"Cliente '{nome}' (ID: {id}) excluído");
    }

    public async Task<List<Cliente>> ObterAniversariantesMesAsync(int mes)
    {
        var clientes = new List<Cliente>();
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(
            "SELECT Id, Nome, Cpf, CpfPlaceholder, DataNascimento, Telefone, Celular, Cidade " +
            "FROM Clientes WHERE MONTH(DataNascimento) = @Mes ORDER BY DAY(DataNascimento)", conn);
        cmd.Parameters.AddWithValue("@Mes", mes);

        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            clientes.Add(new Cliente
            {
                Id = reader.GetInt32(0),
                Nome = reader.GetString(1),
                Cpf = reader.IsDBNull(2) ? null : reader.GetString(2),
                CpfPlaceholder = reader.GetBoolean(3),
                DataNascimento = reader.IsDBNull(4) ? null : reader.GetDateTime(4),
                Telefone = reader.IsDBNull(5) ? null : reader.GetString(5),
                Celular = reader.IsDBNull(6) ? null : reader.GetString(6),
                Cidade = reader.IsDBNull(7) ? null : reader.GetString(7),
            });
        }

        return clientes;
    }

    public async Task<(int Total, int Hoje, int EsteMes)> ObterEstatisticasAsync()
    {
        using var conn = DatabaseService.NovaConexao();
        await conn.OpenAsync();

        using var cmd = new SqlCommand(@"
            SELECT
                COUNT(*) AS Total,
                SUM(CASE WHEN CAST(DataCadastro AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS Hoje,
                SUM(CASE WHEN MONTH(DataNascimento) = MONTH(GETDATE())
                         AND DAY(DataNascimento) BETWEEN DAY(GETDATE()) AND DAY(GETDATE())+6 THEN 1 ELSE 0 END) AS Semana
            FROM Clientes", conn);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2));

        return (0, 0, 0);
    }

    private static void AdicionarParametros(SqlCommand cmd, Cliente c)
    {
        cmd.Parameters.AddWithValue("@Nome", c.Nome);
        cmd.Parameters.AddWithValue("@Cpf", (object?)c.Cpf ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@CpfPh", c.CpfPlaceholder);
        cmd.Parameters.AddWithValue("@Rg", (object?)c.Rg ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Dn", (object?)c.DataNascimento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Tel", (object?)c.Telefone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Cel", (object?)c.Celular ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Email", (object?)c.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@End", (object?)c.Endereco ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Num", (object?)c.Numero ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Comp", (object?)c.Complemento ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Bairro", (object?)c.Bairro ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Cidade", (object?)c.Cidade ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Estado", (object?)c.Estado ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Cep", (object?)c.Cep ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Obs", (object?)c.Observacoes ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Pasta", (object?)c.PastaAnexos ?? DBNull.Value);
    }

    private static Cliente MapearCliente(SqlDataReader r)
    {
        return new Cliente
        {
            Id = r.GetInt32(0),
            Nome = r.GetString(1),
            Cpf = r.IsDBNull(2) ? null : r.GetString(2),
            CpfPlaceholder = r.GetBoolean(3),
            Rg = r.IsDBNull(4) ? null : r.GetString(4),
            DataNascimento = r.IsDBNull(5) ? null : r.GetDateTime(5),
            Telefone = r.IsDBNull(6) ? null : r.GetString(6),
            Celular = r.IsDBNull(7) ? null : r.GetString(7),
            Email = r.IsDBNull(8) ? null : r.GetString(8),
            Endereco = r.IsDBNull(9) ? null : r.GetString(9),
            Numero = r.IsDBNull(10) ? null : r.GetString(10),
            Complemento = r.IsDBNull(11) ? null : r.GetString(11),
            Bairro = r.IsDBNull(12) ? null : r.GetString(12),
            Cidade = r.IsDBNull(13) ? null : r.GetString(13),
            Estado = r.IsDBNull(14) ? null : r.GetString(14),
            Cep = r.IsDBNull(15) ? null : r.GetString(15),
            Observacoes = r.IsDBNull(16) ? null : r.GetString(16),
            PastaAnexos = r.IsDBNull(17) ? null : r.GetString(17),
            DataCadastro = r.GetDateTime(18),
            DataAtualizacao = r.IsDBNull(19) ? null : r.GetDateTime(19)
        };
    }
}
}
