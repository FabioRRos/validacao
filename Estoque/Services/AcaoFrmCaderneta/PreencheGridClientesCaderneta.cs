using Estoque.DATA;
using Estoque.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Services.AcaoFrmCaderneta
{
    internal class PreencheGridClientesCaderneta
    {
        public DataTable GridCliente ()
        {
            var strConnection = new StringConexao().GetConnectionString();

            try
            {
                var connection = new MySqlConnection(strConnection);
                connection.Open();
                var query = "SELECT IdCliente, cliente_Nome, cliente_CPF FROM clientes ";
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
