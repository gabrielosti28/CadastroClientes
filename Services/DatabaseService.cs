using System.Data;
using Microsoft.Data.SqlClient;
using CadastroClientes.Models;

namespace CadastroClientes.Services
{

public static class DatabaseService
{
    public static SqlConnection NovaConexao()
        => new SqlConnection(AppSettings.ConnectionString);

    public static async Task<bool> TestarConexaoAsync()
    {
        try
        {
            using var conn = NovaConexao();
            await conn.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static async Task CriarTabelasAsync()
    {
        using var conn = NovaConexao();
        await conn.OpenAsync();

        var script = @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
            CREATE TABLE Usuarios (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Login NVARCHAR(100) NOT NULL UNIQUE,
                SenhaHash NVARCHAR(500) NOT NULL,
                Nome NVARCHAR(200) NOT NULL,
                Ativo BIT NOT NULL DEFAULT 1,
                DataCriacao DATETIME NOT NULL DEFAULT GETDATE(),
                UltimoAcesso DATETIME NULL
            );

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clientes' AND xtype='U')
            CREATE TABLE Clientes (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Nome NVARCHAR(200) NOT NULL,
                Cpf NVARCHAR(20) NULL,
                CpfPlaceholder BIT NOT NULL DEFAULT 0,
                Rg NVARCHAR(30) NULL,
                DataNascimento DATE NULL,
                Telefone NVARCHAR(20) NULL,
                Celular NVARCHAR(20) NULL,
                Email NVARCHAR(200) NULL,
                Endereco NVARCHAR(300) NULL,
                Numero NVARCHAR(20) NULL,
                Complemento NVARCHAR(100) NULL,
                Bairro NVARCHAR(100) NULL,
                Cidade NVARCHAR(100) NULL,
                Estado NVARCHAR(2) NULL,
                Cep NVARCHAR(10) NULL,
                Observacoes NVARCHAR(MAX) NULL,
                PastaAnexos NVARCHAR(500) NULL,
                DataCadastro DATETIME NOT NULL DEFAULT GETDATE(),
                DataAtualizacao DATETIME NULL
            );

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AuditoriaOperacoes' AND xtype='U')
            CREATE TABLE AuditoriaOperacoes (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                Usuario NVARCHAR(200) NOT NULL,
                Acao NVARCHAR(100) NOT NULL,
                Descricao NVARCHAR(MAX) NULL,
                DataHora DATETIME NOT NULL DEFAULT GETDATE(),
                IpMaquina NVARCHAR(50) NULL
            );

            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='HistoricoSms' AND xtype='U')
            CREATE TABLE HistoricoSms (
                Id INT IDENTITY(1,1) PRIMARY KEY,
                ClienteId INT NULL,
                NomeCliente NVARCHAR(200) NULL,
                Numero NVARCHAR(30) NOT NULL,
                Mensagem NVARCHAR(MAX) NOT NULL,
                Status NVARCHAR(50) NOT NULL,
                Resposta NVARCHAR(MAX) NULL,
                DataHora DATETIME NOT NULL DEFAULT GETDATE()
            );

            -- Adicionar colunas novas em tabelas existentes (migrações)
            IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Clientes') AND name='CpfPlaceholder')
                ALTER TABLE Clientes ADD CpfPlaceholder BIT NOT NULL DEFAULT 0;

            IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('Clientes') AND name='Estado')
                ALTER TABLE Clientes ADD Estado NVARCHAR(2) NULL;
        ";

        using var cmd = new SqlCommand(script, conn);
        cmd.CommandTimeout = 60;
        await cmd.ExecuteNonQueryAsync();
    }
}
}
