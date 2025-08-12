using Estoque.DATA;
using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Estoque.Model
{
    internal class SelectModel
    {
        public bool SelectColunaWhere(string item,string tabela = "")
        {
            string query;
            switch (tabela)
            { 
          
            case "FuncionarioLogin":query = "SELECT * from funcionariosdb WHERE loginFuncionario = @item  LIMIT 1"; break;
            case "FuncionarioSenha": query = "SELECT * from funcionariosdb WHERE senhaFuncionario = @item LIMIT 1"; break;
            case "Cliente": query = "SELECT * from clientes WHERE cliente_CPF = @item LIMIT 1"; break;
                default: query = "SELECT * FROM produtos WHERE codigo_barras = @item LIMIT 1";break;
            }

            string strConnection = new StringConexao().GetConnectionString();
            
 
            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@item", item.Trim());

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        bool retorno =  reader.HasRows;
                        switch (retorno)
                        {
                            case false: return true; break; // Não localizado, retora True = Pode usar
                            default: return false; break; // Localizado, retorna False = Não pode usar
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                // Logar ou exibir erro de forma controlada
                MessageBox.Show($"SEMOD001 - Erro ao buscar produto: {ex.Message}");
                return true; // Retorne false em caso de erro para indicar falha
            }
        }



    }
}
