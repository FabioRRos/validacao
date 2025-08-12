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
    internal class AberturaCaixa
    {
        public bool AberturaDoCaixa (CaixaModel aberturaCaixa)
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
                        insert.Parameters.AddWithValue("@Status", aberturaCaixa.Status);
                        insert.Parameters.AddWithValue("@Operacao", aberturaCaixa.Operacao);
                        insert.Parameters.AddWithValue("@Origem", aberturaCaixa.Origem);
                        insert.Parameters.AddWithValue("@Valor", aberturaCaixa.Valor);
                        insert.Parameters.AddWithValue("@DataHora", aberturaCaixa.DataHora);
                        insert.Parameters.AddWithValue("@Funcionario", aberturaCaixa.Funcionario);
                        insert.Parameters.AddWithValue("@Observacao", aberturaCaixa.Observacao);
                        var reader = insert.ExecuteNonQuery();
                        retorno = reader > 0;

                    }
                }
                

                if (retorno)
                {
                    MessageBox.Show("Entrada Realizada com sucesso!");
                    return retorno;
                }

                else
                {
                    MessageBox.Show("ABTCX002 - Não foi possivel dar entrada!");
                    return retorno;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("ABTCX001 - Erro ao registrar a abertura");
                return retorno;
            }

        }


    }
}
