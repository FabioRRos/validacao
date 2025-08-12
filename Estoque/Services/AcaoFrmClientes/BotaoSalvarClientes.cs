using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmClientes
{
    internal class BotaoSalvarClientes : SelectModel
    {
        public bool SalvarCliente(ClienteModel cliente)
        {
           // SelectModel selectModel = new SelectModel();
          var retornoSelectModel =  SelectColunaWhere(cliente.Cliente_CPF, "Cliente");

            if (!retornoSelectModel)
            {
                MessageBox.Show("CPF ou CNPJ já cadastrado.\nPor favor realize a consulta para validar o cliente!");
                return false;
            }


            // verifica se o nome e o celular estão preenchidos
            if (cliente.Cliente_Nome == "" || cliente.Cliente_Celular == "")
            {
                MessageBox.Show("Nome e celular são campos obrigatórios.");
                return false;
            }

            //Valido o Calculo de CPF e CNPJ pra garantir que não está errado

            ValidaCPFeCNPJModel validaCPFeCNPJModel = new ValidaCPFeCNPJModel(cliente.Cliente_CPF);
            // Se o campo de CPF ou CNPJ estiver vazio, retorna mensagem de vazio.
            if (cliente.Cliente_CPF == "")
            {
                MessageBox.Show("O campo CPF ou CNPJ não pode ser vazio.");
                return false;
            }
            // Se o retorno da classe valida CPF e CNPJ for falso, retorno que os dados estão invalidos.
            else if (!validaCPFeCNPJModel.ValidarCPFeCNPJ())
            {
                MessageBox.Show("CPF ou CNPJ inválido. Por favor, verifique o número digitado.");
                return false;
            }

            // se as duas condições acima não forem atendidas, temos um sucesso então podemos salvar.
            else
            {
                CadastraCliente cadastrarCliente = new CadastraCliente();
                cadastrarCliente.cadastrarNovoCliente(cliente);
                return true; 
            }
        }
    }
}
