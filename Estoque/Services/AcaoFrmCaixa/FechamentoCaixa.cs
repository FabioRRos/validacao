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
    internal class FechamentoCaixa
    {
        public bool FechamentoDoCaixa (CaixaModel fechamentoModel)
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
                        insert.Parameters.AddWithValue("@Status", fechamentoModel.Status);
                        insert.Parameters.AddWithValue("@Operacao", fechamentoModel.Operacao);
                        insert.Parameters.AddWithValue("@Origem", fechamentoModel.Origem);
                        insert.Parameters.AddWithValue("@Valor", fechamentoModel.Valor);
                        insert.Parameters.AddWithValue("@DataHora", fechamentoModel.DataHora);
                        insert.Parameters.AddWithValue("@Funcionario", fechamentoModel.Funcionario);
                        insert.Parameters.AddWithValue("@Observacao", fechamentoModel.Observacao);
                        var reader = insert.ExecuteNonQuery();
                        retorno = reader > 0;

                    }
                }


                if (retorno)
                {
                    MessageBox.Show("Fechamento realizado com sucesso!");
                    return retorno;
                }

                else
                {
                    MessageBox.Show("FECCX002 - Não foi possivel dar entrada!");
                    return retorno;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("FECCX001 - Erro ao registrar a abertura");
                return retorno;
            }
        }

    }
}
