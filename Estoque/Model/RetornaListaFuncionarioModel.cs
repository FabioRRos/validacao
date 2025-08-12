using Estoque.DATA;
using Estoque.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class RetornaListaFuncionarioModel
    {
        private readonly string strConnection = new StringConexao().GetConnectionString();

        public List<FuncionarioModel> RetornaListaFuncionário()
        {
            var funcionarios = new List<FuncionarioModel>();

            string query = "SELECT * FROM funcionariosdb";

            try
            {
                using (var connection = new MySqlConnection(strConnection))
                using (var command = new MySqlCommand(query, connection))
                {
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var funcionario = new FuncionarioModel(
                                idFuncionario: reader.GetInt32("idFuncionario"),
                                loginFuncionario: reader.GetString("loginFuncionario")
                            // Adicione outros campos conforme sua classe FuncionarioModel
                            );

                            funcionarios.Add(funcionario);
                        }
                    }
                }
                return funcionarios;
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao buscar funcionários: {ex.Message}", ex);
            }
        }
    }
}

