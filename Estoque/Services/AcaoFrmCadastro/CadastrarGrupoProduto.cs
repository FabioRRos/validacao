using Estoque.DATA;
using Estoque.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Services
{
    internal class CadastrarGrupoProduto
    {

        public bool CadastrarGrupoProdutoNovo(GrupoProdutoModel grupoProduto)
        {
            var stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();

                    string query = "Insert into grupoprodutos(NomeGrupoProduto) value (@NomeGrupoProduto)";

                    using (var insert = new MySqlCommand(query, connection))
                    {
                        insert.Parameters.AddWithValue("@NomeGrupoProduto", grupoProduto.NomeGrupoProduto);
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

            return false;


        }


    }
}
