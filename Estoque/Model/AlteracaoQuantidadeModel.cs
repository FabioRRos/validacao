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
    internal class AlteracaoQuantidadeModel
    {

        public int Id { get; set; }
        public int Quantidade { get; set; }

        /// <summary>
        /// Metodo para adicionar produto.
        /// </summary>

        public bool AdicionaProduto ()
        {
            var query = @"update produtos 
                        set quantidade = quantidade + @quantidade  
                        where id_produto = @id";
            return RealizaSelect(query);
        }
        /// <summary>
        /// Metodo para remover produto.
        /// </summary>
        public bool RemoveProduto()
        {
            var query = @"update produtos 
                        set quantidade = quantidade - @quantidade 
                        where id_produto = @id";

            return RealizaSelect(query);
        }

        /// <summary>
        /// Metodo que realiza o select para incluir ou remover produto.
        /// </summary>
        public bool RealizaSelect(string query)

        {
            var strConnection = new StringConexao().GetConnectionString();

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();                    

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@quantidade", Quantidade);
                        command.Parameters.AddWithValue("@id", Id);

                        int linhasAfetadas = command.ExecuteNonQuery();

                        bool retorno =  linhasAfetadas > 0;

                        if (retorno)
                        {
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("Nenhuma linha foi alterada. Verifique se o ID do produto está correto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Aqui você pode logar o erro se quiser
                return false;
            }
        }


    }
}
