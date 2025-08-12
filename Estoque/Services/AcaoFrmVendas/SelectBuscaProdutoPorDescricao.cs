using Estoque.DATA;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Services.AcaoFrmVendas
{
    internal class SelectBuscaProdutoPorDescricao
    {
        public DataTable SelectBuscaProdutoDescricao(string descricao)
        {
            var query = "select * from produtos where nome_produto like @descricao";
            return Select(descricao, query);
        }

        public DataTable SelectBuscaProdutoCod(string cod)
        {
            var query = "select * from produtos where codigo_barras like @descricao";
            return Select(cod, query);
        }





        public DataTable Select(string descricao, string query)
        {
            var strConnection = new StringConexao().GetConnectionString();

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();

                    using (var da = new MySqlDataAdapter(query, connection))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@descricao", "%" + descricao + "%");

                        var dt = new DataTable();
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                // Aqui você pode logar o erro, se desejar
                return null;
            }
        }


    }
}
