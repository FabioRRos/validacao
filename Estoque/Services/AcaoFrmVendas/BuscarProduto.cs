using Estoque.DATA;
using Estoque.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmVendas
{
    internal class BuscarProduto
    {


        ProdutoModel produto = new ProdutoModel();
        public string strConnection = new StringConexao().GetConnectionString();


        public ProdutoModel BuscarProdutoCodigoBarras(string codigoBarras)
        {
            string query = "SELECT * FROM produtos WHERE codigo_barras = @codigoBarras";

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@codigoBarras", codigoBarras);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            produto.IdProdutos = reader.GetInt32("id_produto");
                            produto.NomeProduto = reader.GetString("nome_produto");
                            produto.CodigoBarras = reader.GetString("codigo_barras");
                            produto.Grupo = reader.GetString("grupo");
                            produto.Preco = reader.GetDecimal("preco");
                            produto.Quantidade = reader.GetInt32("quantidade");
                            produto.Anotacao = reader.GetString("anotacao");
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
                return produto;

            }
            catch (Exception ex)
            {

                MessageBox.Show("BUPROD001 - Produto não localizado");
                return null;

            }

        }
    }
}
