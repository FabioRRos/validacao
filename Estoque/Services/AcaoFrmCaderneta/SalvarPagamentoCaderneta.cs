using Estoque.DATA;
using Estoque.Model;
using System;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmCaderneta
{
    internal class SalvarPagamentoCaderneta
    {
        public void SalvarPagamentoSaldoDevedor(CadernetaCliente caderneta)
        {

            StringConexao stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();


            try
            {
                using (var connection = new MySql.Data.MySqlClient.MySqlConnection(strConnection))
                {
                    connection.Open();

                    string query = @"INSERT INTO ContaCliente (
                                    IdCliente, NomeCliente, CPF_CNPJCliente, ValorTransacao,TipoTransacao, DataTransacao, OBSTransacao, Atendente)
                                    VALUES (@IdCliente, @NomeCliente, @CPF_CNPJCliente, @ValorTransacao,@TipoTransacao, @DataTransacao, @OBSTransacao, @Atendente);";

                    using (var insert = new MySql.Data.MySqlClient.MySqlCommand(query, connection))
                    {

                        insert.Parameters.AddWithValue("@IdCliente", caderneta.IdCliente);
                        insert.Parameters.AddWithValue("@NomeCliente", caderneta.NomeCliente);
                        insert.Parameters.AddWithValue("@CPF_CNPJCliente", caderneta.CPF_CNPJCliente);
                        insert.Parameters.AddWithValue("@ValorTransacao", caderneta.ValorTransacao);
                        insert.Parameters.AddWithValue("@TipoTransacao", caderneta.TipoTransacao);
                        insert.Parameters.AddWithValue("@DataTransacao", caderneta.DataTransacao);
                        insert.Parameters.AddWithValue("@OBSTransacao", caderneta.OBSTransacao);
                        insert.Parameters.AddWithValue("@Atendente", caderneta.Atendente);


                        insert.ExecuteNonQuery();

                        MessageBox.Show($"Pagamento registrado com na caderneta do {caderneta.NomeCliente} !");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SVPAG001 - Erro ao salvar pagamento, tente novamente " + ex.Message);
            }
        }
    }
}
