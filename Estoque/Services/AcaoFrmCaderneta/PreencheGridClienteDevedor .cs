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

namespace Estoque.Services.AcaoFrmCaderneta
{
    internal class PreencherGridClienteDevedor
    {
        public DataTable GridClienteDevedor (string tabela,string valorBusca)
        {
            var strConnection = new StringConexao().GetConnectionString();
            string query;
            switch (tabela)
            {
                case "CPF": query = "SELECT * FROM contacliente where  CPF_CNPJCliente = @ValorBusca "; break;
                case "NOME": query = "SELECT * FROM contacliente where  NomeCliente = @ValorBusca "; break;
                case "ID": query = "SELECT * FROM contacliente where  IdCliente = @ValorBusca "; break;
                case "IDVendas": query = "SELECT * FROM vendas where  Id_cliente_venda = @ValorBusca "; break;
                case "IdItensVenda": query = "SELECT * FROM itensvenda where  Id_venda = @ValorBusca "; break;
                default: query = "SELECT * FROM contacliente where  IdCliente = @ValorBusca "; break;
            }

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ValorBusca",valorBusca.Trim());
                    connection.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter(command);
                    var dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Nenhum registro encontrado.");
                        return null;
                    }
                    return dt;
                }               
            }
            catch (Exception ex)
            {
                MessageBox.Show("COCLI0002 - Erro ao conectar ao banco de dados");
                return null;
            }
        }
    }
}
