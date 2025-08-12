using Estoque.DATA;
using Estoque.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmCaixa
{
    internal class SangriaCaixa
    {
        public bool SangriaDoCaixa(CaixaModel sangriaCaixa)
        {


            var stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();
            bool retorno = false;
            string query = @"insert into caixadinheiro (Status,
                                                               Operacao,
                                                               Origem,
                                                               Valor,
                                                               DataHora,
                                                               Funcionario,
                                                               Observacao)VALUES
                                                             (@Status,
                                                               @Operacao,
                                                               @Origem,
                                                               @Valor,
                                                               @DataHora,
                                                               @Funcionario,
                                                               @Observacao);";


            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();
                    using (var insert = new MySqlCommand(query, connection))
                    {
                        insert.Parameters.AddWithValue("@Status", sangriaCaixa.Status);
                        insert.Parameters.AddWithValue("@Operacao", sangriaCaixa.Operacao);
                        insert.Parameters.AddWithValue("@Origem", sangriaCaixa.Origem);
                        insert.Parameters.AddWithValue("@Valor", sangriaCaixa.Valor);
                        insert.Parameters.AddWithValue("@DataHora", sangriaCaixa.DataHora);
                        insert.Parameters.AddWithValue("@Funcionario", sangriaCaixa.Funcionario);
                        insert.Parameters.AddWithValue("@Observacao", sangriaCaixa.Observacao);
                        var reader = insert.ExecuteNonQuery();
                        retorno = reader > 0;

                    }
                }


                if (retorno)
                {
                    MessageBox.Show("Sangria Realizada com sucesso!");
                    return retorno;
                }

                else
                {
                    MessageBox.Show("SGCX002 - Não foi possivel realizar a sangria!");
                    return retorno;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("SGCX001 - Erro ao registrar a Sangria");
                return retorno;
            }



        }
    }
}
    
