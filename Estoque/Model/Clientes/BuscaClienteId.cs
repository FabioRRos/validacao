using Estoque.DATA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model.Clientes
{
    internal class BuscaClienteId
    {
        private readonly string strConnection = new StringConexao().GetConnectionString();


        public ClienteModel SelectWhereId(int idCliente)
        {
            var cliente = new ClienteModel();
    
            string query = "select * from clientes where idCliente = @idCliente";

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idCliente", idCliente);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            cliente.IdCliente = idCliente;
                            cliente.Cliente_Nome = reader.GetString(reader.GetOrdinal("cliente_Nome"));
                            cliente.Cliente_CPF = reader.GetString(reader.GetOrdinal("cliente_Cpf"));
                        }
                        else
                        {
                            return null; 
                        }
                    }
                }
                return cliente;
            }
            catch (Exception ex)
            {
                throw new Exception($"BUSCLI001 - Erro ao buscar Cliente: {ex.Message}", ex);
            }
        }
    }
}
