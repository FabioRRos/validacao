using Estoque.DATA;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Model
{
    internal class StatusCaixa
    {
        public CaixaModel caixaModel = new CaixaModel();
        public void StatusDoCaixa()
        {

            string query = @"SELECT * FROM caixadinheiro ORDER BY id DESC LIMIT 1;";
            string strConnection = new StringConexao().GetConnectionString();
            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())

                        {
                            caixaModel.Status = Convert.ToBoolean(reader["Status"]);
                            caixaModel.Operacao = reader["Operacao"].ToString();
                            caixaModel.Origem = reader["Origem"].ToString();
                            caixaModel.Valor = Convert.ToDecimal(reader["Valor"]);
                            caixaModel.DataHora = Convert.ToDateTime(reader["DataHora"]);
                            caixaModel.Funcionario = reader["Funcionario"].ToString();
                            caixaModel.Observacao = reader["Observacao"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"SEMOD001 - Erro ao buscar produto: {ex.Message}");
                return; 
            }
        }

        public bool CaixaAberto()
        {
            StatusDoCaixa();
            if (caixaModel.Status == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public decimal ValorCaixa()
        {
            StatusDoCaixa();

            if (caixaModel.Status == true)
            {
                return caixaModel.Valor;
            }
            else
            {
                return 0;
            }
        }


    }
}
