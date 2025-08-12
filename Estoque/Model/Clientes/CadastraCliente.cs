using Estoque.DATA;
using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmClientes
{
    internal class CadastraCliente
    {
        public void cadastrarNovoCliente(ClienteModel novoCliente)
        {

            StringConexao stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();

            try
            {
                using (var connection = new MySql.Data.MySqlClient.MySqlConnection(strConnection))
                {
                    connection.Open();
                    string query = @"INSERT INTO clientes (Cliente_Nome, Cliente_CPF, Cliente_Telefone, Cliente_Celular, Cliente_Rua, Cliente_Numero, Cliente_CEP, Cliente_Bairro, Cliente_Cidade, Cliente_Estado, Cliente_Pais, Cliente_Email) 
                                VALUES (@Cliente_Nome,@Cliente_CPF, @Cliente_Telefone, @Cliente_Celular, @Cliente_Rua, @Cliente_Numero, @Cliente_CEP, @Cliente_Bairro, @Cliente_Cidade, @Cliente_Estado, @Cliente_Pais, @Cliente_Email)";
                    using (var insert = new MySql.Data.MySqlClient.MySqlCommand(query, connection))
                    {
                        insert.Parameters.AddWithValue("@Cliente_Nome", novoCliente.Cliente_Nome);
                        insert.Parameters.AddWithValue("@Cliente_CPF", novoCliente.Cliente_CPF);
                        insert.Parameters.AddWithValue("@Cliente_Telefone", novoCliente.Cliente_Telefone);
                        insert.Parameters.AddWithValue("@Cliente_Celular", novoCliente.Cliente_Celular);
                        insert.Parameters.AddWithValue("@Cliente_Rua", novoCliente.Cliente_Rua);
                        insert.Parameters.AddWithValue("@Cliente_Numero", novoCliente.Cliente_Numero);
                        insert.Parameters.AddWithValue("@Cliente_CEP", novoCliente.Cliente_CEP);
                        insert.Parameters.AddWithValue("@Cliente_Bairro", novoCliente.Cliente_Bairro);
                        insert.Parameters.AddWithValue("@Cliente_Cidade", novoCliente.Cliente_Cidade);
                        insert.Parameters.AddWithValue("@Cliente_Estado", novoCliente.Cliente_Estado);
                        insert.Parameters.AddWithValue("@Cliente_Pais", novoCliente.Cliente_Pais);
                        insert.Parameters.AddWithValue("@Cliente_Email", novoCliente.Cliente_Email);


                        insert.ExecuteNonQuery();

                        MessageBox.Show("Novo cliente cadastrado com sucesso!");


                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("CADCLI001 - Erro ao conectar ao banco de dados: " + ex.Message);


            }
        }
    }
}
