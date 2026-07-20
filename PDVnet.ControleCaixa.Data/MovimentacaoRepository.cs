using System;
using System.Collections.Generic;
using System.Text;
using PDVnet.ControleCaixa.Model;
using Microsoft.Data.SqlClient;
using System.Data;

namespace PDVnet.ControleCaixa.Data
{
    public class MovimentacaoRepository
    {
        public void Cadastrar(MovimentacaoCaixa movimentacao)
        {
            // Implementar a lógica para cadastrar a movimentação no banco de dados
            string sql = @"
                INSERT INTO  MovimentacaoCaixa
                    (Descricao, Tipo, Categoria, Valor)
                VALUES
                    (@Descricao, @Tipo, @Categoria, @Valor)";

            using SqlConnection conexao = ConnectionHelper.CriarConexao();
            using SqlCommand comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Descricao", SqlDbType.VarChar, 200).Value = movimentacao.Descricao;
            comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = movimentacao.Tipo;
            comando.Parameters.Add("@Categoria", SqlDbType.VarChar, 100).Value = (object?)movimentacao.Categoria ?? DBNull.Value;
            comando.Parameters.Add("@Valor", SqlDbType.Decimal).Value = movimentacao.Valor;

            conexao.Open();
            comando.ExecuteNonQuery();
        }
        public List<MovimentacaoCaixa> Listar()
        {
            List<MovimentacaoCaixa> movimentacoes = new List<MovimentacaoCaixa>();
            string sql = @"
            SELECT
                Id
                ,Descricao
                ,Tipo
                ,Categoria
                ,Valor
                ,DataMovimento
                ,Status
            FROM 
                MovimentacaoCaixa
            WHERE 
                Status = 1";

            using SqlConnection conexao = ConnectionHelper.CriarConexao();
            using SqlCommand comando = new SqlCommand(sql, conexao);

            conexao.Open();
            using SqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                MovimentacaoCaixa movimentacao = new MovimentacaoCaixa
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Descricao = reader.GetString(reader.GetOrdinal("Descricao")),
                    Tipo = reader.GetInt32(reader.GetOrdinal("Tipo")),
                    Categoria = reader.IsDBNull(reader.GetOrdinal("Categoria")) ? null : reader.GetString(reader.GetOrdinal("Categoria")),
                    Valor = reader.GetDecimal(reader.GetOrdinal("Valor")),
                    DataMovimento = reader.GetDateTime(reader.GetOrdinal("DataMovimento")),
                    Status = reader.GetBoolean(reader.GetOrdinal("Status"))
                };
                movimentacoes.Add(movimentacao);
            }
            return movimentacoes;
        }
        public void Atualizar(MovimentacaoCaixa movimentacao)
        {
            string sql = @"
                UPDATE MovimentacaoCaixa
                SET
                    Descricao = @Descricao,
                    Tipo = @Tipo,
                    Categoria = @Categoria,
                    Valor = @Valor
                WHERE Id = @Id";

            using SqlConnection conexao = ConnectionHelper.CriarConexao();
            using SqlCommand comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Descricao", SqlDbType.VarChar, 200).Value = movimentacao.Descricao;
            comando.Parameters.Add("@Tipo", SqlDbType.Int).Value = movimentacao.Tipo;
            comando.Parameters.Add("@Categoria", SqlDbType.VarChar, 100).Value = (object?)movimentacao.Categoria ?? DBNull.Value;
            comando.Parameters.Add("@Valor", SqlDbType.Decimal).Value = movimentacao.Valor;
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = movimentacao.Id;

            conexao.Open();
            comando.ExecuteNonQuery();
        }
        public void Excluir(int id)
        {
            string sql = @"
                UPDATE MovimentacaoCaixa
                SET Status = 0
                WHERE Id = @Id";

            using SqlConnection conexao = ConnectionHelper.CriarConexao();
            using SqlCommand comando = new SqlCommand(sql, conexao);

            comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            conexao.Open();
            comando.ExecuteNonQuery();
        }

     public List<MovimentacaoCaixa> Filtrar(
     DateTime? dataInicial,
     DateTime? dataFinal,
     int? tipo,
     string? categoria)
        {
            var movimentacoes = new List<MovimentacaoCaixa>();

            string sql = @"
            SELECT 
                Id 
                ,Descricao 
                ,Tipo
                ,Categoria 
                ,Valor 
                ,DataMovimento 
                ,Status
            FROM 
                MovimentacaoCaixa
            WHERE 
                Status = 1";

            if (dataInicial.HasValue)
            {
                sql += " AND DataMovimento >= @DataInicial";
            }

            if (dataFinal.HasValue)
            {
                sql += " AND DataMovimento < @DataFinal";
            }

            if (tipo.HasValue)
            {
                sql += " AND Tipo = @Tipo";
            }

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                sql += " AND Categoria = @Categoria";
            }

            using var conexao = ConnectionHelper.CriarConexao();
            using var comando = new SqlCommand(sql, conexao);

            if (dataInicial.HasValue)
            {
                comando.Parameters.AddWithValue("@DataInicial", dataInicial.Value.Date);
            }

            if (dataFinal.HasValue)
            {
                comando.Parameters.AddWithValue("@DataFinal", dataFinal.Value.Date.AddDays(1));
            }

            if (tipo.HasValue)
            {
                comando.Parameters.AddWithValue("@Tipo", tipo.Value);
            }

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                comando.Parameters.AddWithValue("@Categoria", categoria);
            }

            conexao.Open();

            using var reader = comando.ExecuteReader();

            while (reader.Read())
            {
                var movimentacao = new MovimentacaoCaixa
                {
                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                    Descricao = reader.GetString(reader.GetOrdinal("Descricao")),
                    Tipo = reader.GetInt32(reader.GetOrdinal("Tipo")),
                    Categoria = reader.IsDBNull(reader.GetOrdinal("Categoria"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("Categoria")),
                    Valor = reader.GetDecimal(reader.GetOrdinal("Valor")),
                    DataMovimento = reader.GetDateTime(reader.GetOrdinal("DataMovimento")),
                    Status = reader.GetBoolean(reader.GetOrdinal("Status"))
                };

                movimentacoes.Add(movimentacao);
            }

            return movimentacoes;
        }
    }
}
