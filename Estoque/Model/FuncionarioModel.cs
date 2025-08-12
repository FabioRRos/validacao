using Estoque.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class FuncionarioModel
    {
        public int IdFuncionario { get; set; }
        public string LoginFuncionario { get; private set; }
        public string SenhaFuncionario { get; private set; }

        public FuncionarioModel()
        {

        }

        public FuncionarioModel(string loginFuncionario, string senhaFuncionario)
        {
            if (string.IsNullOrWhiteSpace(loginFuncionario)) throw new ArgumentNullException(nameof(loginFuncionario));
            if (string.IsNullOrWhiteSpace(senhaFuncionario)) throw new ArgumentNullException(nameof(senhaFuncionario));

            LoginFuncionario = loginFuncionario;
            SenhaFuncionario = senhaFuncionario;
        }

        public FuncionarioModel(int idFuncionario, string loginFuncionario)
        {
            IdFuncionario = idFuncionario;
            LoginFuncionario = loginFuncionario;
        }

        public FuncionarioModel RetornaFuncionario ()
        {
            return new FuncionarioModel(IdFuncionario, LoginFuncionario);
        }
    }
}
