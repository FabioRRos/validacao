using Estoque.DATA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Model.CRUD_Pagamento
{
    internal class C_Pagamento
    {
        public void InserirPagamento(PagamentoModel pagamento)
        {
            StringConexao stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();

            try
            {
                using (var connection = new MySql.Data.MySqlClient.MySqlConnection(strConnection))
                {
                    connection.Open();
                    string query = @"insert into Pagamentos (IdVenda,TipoPagamento,ValorPago,Parcelas,ValorParcela,DataPagamento)
                                    values (@IdVenda,@TipoPagamento,@ValorPago,@Parcelas,@ValorParcela,@DataPagamento)";
                    using (var insert = new MySql.Data.MySqlClient.MySqlCommand(query, connection))
                    {
                        insert.Parameters.AddWithValue("@IdVenda", pagamento.IdVenda);
                        insert.Parameters.AddWithValue("@TipoPagamento", pagamento.TipoPagamento);
                        insert.Parameters.AddWithValue("@ValorPago", pagamento.ValorPago);
                        insert.Parameters.AddWithValue("@Parcelas", pagamento.Parcelas);
                        insert.Parameters.AddWithValue("@ValorParcela", pagamento.ValorParcela);
                        insert.Parameters.AddWithValue("@DataPagamento", pagamento.DataPagamento);
                        //Preparado para retornar true or false se necessário
                        
                        bool retorno =  insert.ExecuteNonQuery() >0;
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
