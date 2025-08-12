using Estoque.DATA;
using Estoque.Model;
using Estoque.Services.AcaoFrmImportacaoLote;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmVendas
{
    internal class RegistrarVendas
    {

        public int RegistrarNovaVendas(VendaModel venda)
        {
            int novoIdVenda = 0;
            var stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();
            

            try
            {
                

                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();

                    string query = @"
        INSERT INTO vendas (
            Id_cliente_venda,
            Valor_venda,
            Data_venda,
            FormaPag_venda,
            Id_vendedor_venda,
            Obs_venda,
            Valor_desconto, 
            Valor_final
                
        ) VALUES (
            @Id_cliente_venda,
            @Valor_venda,
            @Data_venda,
            @FormaPag_venda,
            @Id_vendedor_venda,
            @Obs_venda,
            @Valor_desconto,
            @Valor_final
        );";

                    using (var insert = new MySqlCommand(query, connection))
                    {
                        insert.Parameters.AddWithValue("@Id_cliente_venda", venda.Id_cliente_venda);
                        insert.Parameters.AddWithValue("@Valor_venda", venda.Valor_venda);
                        insert.Parameters.AddWithValue("@Data_venda", venda.Data_venda);
                        insert.Parameters.AddWithValue("@FormaPag_venda", venda.FormaPag_venda);
                        insert.Parameters.AddWithValue("@Id_vendedor_venda", venda.Id_vendedor_venda);
                        insert.Parameters.AddWithValue("@Obs_venda", venda.Obs_venda);
                        insert.Parameters.AddWithValue("@Valor_desconto", venda.Valor_desconto);
                        insert.Parameters.AddWithValue("@Valor_final", venda.Valor_final);

                        int rowsAffected = insert.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // Captura o ID gerado automaticamente
                            novoIdVenda = Convert.ToInt32(insert.LastInsertedId);
                           
                            return novoIdVenda; // Retorna o novo ID da venda
                        }
                        else
                        {
                            MessageBox.Show("Erro ao salvar venda.");
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("FRMVDA001 - Erro ao registrar venda: " + ex.Message);
            }
            return novoIdVenda;
        }

        public bool RegistrarItensNovaVendas(List<ItemVendaModel> itensParaRegistrar)
        {
            var stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();

            using (var connection = new MySqlConnection(strConnection))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    string query = @"INSERT INTO ItensVenda (
                                IdProdutos,
                                Id_venda,
                                NomeProdutos,
                                CodigoBarras,
                                PrecoUnitario,
                                Quantidade,
                                PrecoTotal,
                                Anotacao
                             ) VALUES (
                                @IdProdutos,
                                @Id_venda,
                                @NomeProdutos,
                                @CodigoBarras,
                                @PrecoUnitario,
                                @Quantidade,
                                @PrecoTotal,
                                @Anotacao
                             );";

                    try
                    {
                        foreach (var item in itensParaRegistrar)
                        {
                            using (var comando = new MySqlCommand(query, connection, transaction))
                            {
                                comando.Parameters.AddWithValue("@IdProdutos", item.IdProdutos);
                                comando.Parameters.AddWithValue("@Id_venda", item.Id_venda);
                                comando.Parameters.AddWithValue("@NomeProdutos", item.NomeProdutos);
                                comando.Parameters.AddWithValue("@CodigoBarras", item.CodigoBarras);
                                comando.Parameters.AddWithValue("@PrecoUnitario", item.PrecoUnitario);
                                comando.Parameters.AddWithValue("@Quantidade", item.Quantidade);
                                comando.Parameters.AddWithValue("@PrecoTotal", item.PrecoTotal);
                                comando.Parameters.AddWithValue("@Anotacao", item.Anotacao ?? "");

                                comando.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                       
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("FRMVDA002 - Erro ao registrar itens da venda: " + ex.Message);
                        return false;
                    }
                }
            }
        }

    }
}
