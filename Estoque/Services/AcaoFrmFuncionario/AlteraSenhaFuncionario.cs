using Estoque.DATA;
using Estoque.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmFuncionario
{
    internal class AlteraSenhaFuncionario
    {
        public AlteraSenhaFuncionario()
        {

        }

        public AlteraSenhaFuncionario(FuncionarioModel funcionario, string novaSenha)
        {
            Funcionario = funcionario;
            this.novaSenha = novaSenha;
        }

        public FuncionarioModel Funcionario { get; set; }
         protected string novaSenha { get; set; }



        public bool GetPassword()
        {
            var stringConexao = new StringConexao();
            string strConnection = stringConexao.GetConnectionString();
            int idFuncionario;
            try
            {
                using (var connection = new MySqlConnection(strConnection))
                {
                    connection.Open();
                    string queryBuscaId = "SELECT idFuncionario FROM funcionariosdb WHERE loginFuncionario = @login AND senhaFuncionario = @senha";

                    using (var select = new MySqlCommand(queryBuscaId, connection))
                    {
                        select.Parameters.AddWithValue("@login", Funcionario.LoginFuncionario);
                        select.Parameters.AddWithValue("@senha", Funcionario.SenhaFuncionario);
                        idFuncionario = Convert.ToInt32(select.ExecuteScalar());
                        
                    }

                    string queryUpdate = "UPDATE funcionariosdb SET senhaFuncionario = @novaSenha WHERE idFuncionario = @idFuncionario";

                    using (var insert = new MySqlCommand(queryUpdate, connection))
                    {
                        insert.Parameters.AddWithValue("@novaSenha", novaSenha);
                        insert.Parameters.AddWithValue("@idFuncionario", idFuncionario);
                        int rowsAffected = insert.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Senha alterada com sucesso!");
                            return true;
                        }
                        else
                        {
                            MessageBox.Show("ALTSEN001 - Erro ao alterar a senha. Tente novamente.");
                            return false;
                        }
                    }


                }
            }
            catch
            {
                MessageBox.Show("ALTSEN002 - Erro Inesperado, tente novamente mais tarde.");
            }

            return false;
        }


        public bool ValidaLoginESenha(string login, string senha)
        {
            var query = "SELECT idFuncionario from funcionariosdb WHERE loginFuncionario = @login and senhaFuncionario = @senha  LIMIT 1";
                         //SELECT idFuncionario FROM funcionariosdb WHERE loginFuncionario = 'FabioRos' AND senhaFuncionario = 'Pastel'
            string strConnection = new StringConexao().GetConnectionString();


            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@senha", senha);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        bool retorno = reader.HasRows;
                            return retorno; // Retorna true se encontrou o login e senha, false caso contrário

                    }
                }
            }
            catch (Exception ex)
            {
                // Logar ou exibir erro de forma controlada
                MessageBox.Show($"ALTSENH001 - Erro ao buscar produto: {ex.Message}");
                return false; // Retorne false em caso de erro para indicar falha
            }
        }


    }    
    
}

