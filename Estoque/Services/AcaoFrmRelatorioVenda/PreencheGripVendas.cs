using Estoque.DATA;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmRelatorioVenda
{
    internal class PreencheGripVendas
    {

        private readonly string dataInicioSQL;
        private readonly string dataFinalSQL;
        private readonly int idFuncionario;


        public PreencheGripVendas(string dataInicioSQL, string dataFinalSQL)
        {
            this.dataInicioSQL = dataInicioSQL;
            this.dataFinalSQL = dataFinalSQL;
        }

        public PreencheGripVendas(string dataInicioSQL, string dataFinalSQL, int idFuncionario)
        {
            this.dataInicioSQL = dataInicioSQL;
            this.dataFinalSQL = dataFinalSQL;
            this.idFuncionario = idFuncionario;
        }

        public DataTable GridRelatorio()
        {
            var command = "";

            var query = @"SELECT  v.*, c.cliente_Nome AS NomeCliente,f.loginFuncionario AS NomeVendedor
                    FROM 
                        vendas v
                    JOIN 
                        clientes c ON v.Id_cliente_venda = c.IdCliente

                    JOIN 
                        funcionariosdb f ON v.Id_vendedor_venda = f.idFuncionario
                    WHERE 

                            v.Data_venda BETWEEN @dataIn AND @dataFin
                        ORDER BY 
                            v.Data_venda ASC";


            if (idFuncionario > 0)

            {
                 query = @"SELECT  v.*, c.cliente_Nome AS NomeCliente,f.loginFuncionario AS NomeVendedor
                    FROM 
                        vendas v
                    JOIN 
                        clientes c ON v.Id_cliente_venda = c.IdCliente

                    JOIN 
                        funcionariosdb f ON v.Id_vendedor_venda = f.idFuncionario
                    WHERE 
                        v.Data_venda BETWEEN @dataIn AND @dataFin 
                        AND v.Id_vendedor_venda = @idFuncionario
                    ORDER BY 
                        v.Data_venda ASC";

            }

            var strConnection = new StringConexao().GetConnectionString();
            var dt = new DataTable();

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();

                    using (var da = new MySqlDataAdapter(query, connection))
                    {
                        
                        if (da.SelectCommand != null)
                        {
                            da.SelectCommand.Parameters.AddWithValue("@dataIn", dataInicioSQL);
                            da.SelectCommand.Parameters.AddWithValue("@dataFin", dataFinalSQL);

                            if (idFuncionario > 0)
                                da.SelectCommand.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                        }

                        da.Fill(dt);
                    }
                }

                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar dados: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

        }
    }
}
