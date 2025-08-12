using Estoque.Model;
using Estoque.Model.Clientes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.RelatoriosEImpressao.CupomFiscal
{
    internal class FechamentoCupom
    {
        public FechamentoCupom(VendaModel venda)
        {
            this.venda = venda;
        }

        public VendaModel venda  { get; set; }
        public string FechamentoVenda()
        {
            // Busca o cliente pelo ID da venda
            BuscaClienteId buscaClienteId = new BuscaClienteId();
            var cliente = new ClienteModel();
            cliente = buscaClienteId.SelectWhereId(venda.Id_cliente_venda);

            StringBuilder retorno = new StringBuilder();
            // Cabeçalho 
            retorno.AppendLine($"Total Nota: {venda.Valor_venda:C} ");
            retorno.AppendLine($"Forma de pagamento: {venda.FormaPag_venda} ");
          //  retorno.AppendLine("============================================");
            retorno.AppendLine("-----------------------------------------------");
            retorno.AppendLine($"Vendedor: {Vendedor(venda.Id_vendedor_venda)}");
            retorno.AppendLine("-----------------------------------------------");
            if (venda.FormaPag_venda == "Caderneta")
            {
                retorno.AppendLine();
                retorno.AppendLine(Centralizar("_____________________________"));
                retorno.AppendLine(Centralizar ($"{cliente.Cliente_Nome} - {cliente.Cliente_CPF}"));
                retorno.AppendLine("-----------------------------------------------");
            }
                return retorno.ToString();
        }



        public string Vendedor(int IdFuncionario)
        {
            RetornaListaFuncionarioModel retornaListaFuncionarioModel = new RetornaListaFuncionarioModel();
           var  funcionarios = retornaListaFuncionarioModel.RetornaListaFuncionário();
            foreach (var funcionario in funcionarios)
            {
                if (funcionario.IdFuncionario == IdFuncionario)
                {
                    return funcionario.LoginFuncionario;
                }
            }
            return "Caixa.";
        }

        public string PagamentoCartao(string formaPagamento)
        {
            return string.Empty;

        }

        private string Centralizar(string texto, int largura = 43)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            if (texto.Length >= largura)
                return texto.Substring(0, largura);

            int espacos = (largura - texto.Length) / 2;
            return new string(' ', espacos) + texto;
        }

        public string PagamentoDinheiro()
        {
            return "TESTE";
        }
    }
}
