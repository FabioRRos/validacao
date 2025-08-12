using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Estoque.DATA;
using MySql.Data.MySqlClient;

namespace Estoque.Services
{
    internal class CadastrarProduto
    {
        public bool CadastroProduto (ProdutoModel produto)
        {
            var stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();
            try 
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();
                    string query = "INSERT INTO produtos(nome_produto,codigo_barras,grupo,preco, quantidade,anotacao) values(@nome_produto, @codigo_barras, @grupo, @preco, @quantidade, @anotacao)";

                    using (var insert = new MySqlCommand(query, connection))
                    {
                        insert.Parameters.AddWithValue("@nome_produto", produto.NomeProduto);
                        insert.Parameters.AddWithValue("@codigo_barras", produto.CodigoBarras);
                        insert.Parameters.AddWithValue("@grupo", produto.Grupo);
                        insert.Parameters.AddWithValue("@preco", (produto.Preco));
                        insert.Parameters.AddWithValue("@quantidade", produto.Quantidade);
                        insert.Parameters.AddWithValue("@anotacao", produto.Anotacao);

                        int rowsAffected = insert.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            return true; 
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               
                return false;
            }
            
        }

    }
}
