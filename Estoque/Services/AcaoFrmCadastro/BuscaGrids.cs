using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using Estoque.Formularios;
using System.Windows.Forms;
using Estoque.DATA;



namespace Estoque.Services
{
    internal class BuscaGrids
    {
       
        public DataTable PreencherGrid()
        {
            var strConnection = new StringConexao().GetConnectionString();
            
            try
            {
                var connection = new MySqlConnection(strConnection);
                connection.Open();

                var query = "SELECT * FROM produtos";  
                MySqlDataAdapter da = new MySqlDataAdapter(query, connection);
                var dt = new DataTable();
                da.Fill(dt);
               
                return dt;

            }
            catch (Exception ex)
            {

                return null;

            }



        }



        public DataTable PreencherGridGrupoProduto()
        {
            var strConnection = new StringConexao().GetConnectionString();

            try
            {
                var connection = new MySqlConnection(strConnection);
                connection.Open();

                var query = "SELECT * FROM grupoprodutos";
                MySqlDataAdapter da = new MySqlDataAdapter(query, connection);
                var dt = new DataTable();
                da.Fill(dt);

                return dt;

            }
            catch (Exception ex)
            {

                return null;

            }



        }



    }
}
