using Estoque.DATA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services
{

    internal class BuscaGrupoProdutos
    {
        
      
        public List<string> BuscarGrupo()
        {
            var strConnection = new StringConexao().GetConnectionString();
            List<string> grupos = new List<string>();
            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();
                    string query = "SELECT NomeGrupoProduto FROM grupoprodutos";
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        grupos.Add(reader["NomeGrupoProduto"].ToString());
                    }
                    return grupos;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao buscar grupos de produtos: " + ex.Message);
                return null;
            }


        }
    }
}
