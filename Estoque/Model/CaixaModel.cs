using Estoque.Services.AcaoFrmCaixa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Model
{
    internal class CaixaModel
    {


            public CaixaModel()                   
            {
               
            }
            public CaixaModel(
                                bool status,
                                string operacao,
                                string origem,
                                decimal valor,
                                DateTime dataHora,
                                string funcionario,
                                string observacao)
            {
               
                Status = status;
                Operacao = operacao;
                Origem = origem;
                Valor = valor;
                DataHora = dataHora;
                Funcionario = funcionario;
                Observacao = observacao;
            }

            
            public bool Status { get; set; } // Ex: abertura, fechamento, sangria
            public string Operacao { get; set; } // Ex: entrada, saída, pagamento
            public string Origem { get; set; } // Ex: venda, caixa anterior
            public decimal Valor { get; set; }
            public DateTime DataHora { get; set; }
            public string Funcionario { get; set; }
            public string Observacao { get; set; }



        public bool AberturaCaixa(decimal valorAbertura, string funcionárioAbertura,string observacao)
        {
            var caixaDinheiro = new CaixaModel(
                true,
                "Entrada",
                "Abertura Caixa",
                valorAbertura,
                DateTime.Now,
                funcionárioAbertura,
                observacao);
            var aberturaCaixa = new AberturaCaixa();
            bool retorno =   aberturaCaixa.AberturaDoCaixa(caixaDinheiro);
            return retorno;
        }

        public bool EntradaVenda(decimal valorEntrada, string funcionárioEntrada, string observacao)
        {
            var caixaDinheiro = new CaixaModel(
                true,
                "Entrada",
                "Venda",
                valorEntrada,
                DateTime.Now,
                funcionárioEntrada,
                observacao);
            var aberturaCaixa = new AberturaCaixa();
            bool retorno = aberturaCaixa.AberturaDoCaixa(caixaDinheiro);
            return retorno;
        }


        public bool FechamentoCaixa(decimal valorAbertura, string funcionárioAbertura, string observacao)
        {
            var caixaDinheiro = new CaixaModel(
                false,
                "Saida",
                "Fechamento Caixa",
                valorAbertura,
                DateTime.Now,
                funcionárioAbertura,
                observacao);

            var fechamentoCaixa = new FechamentoCaixa();
            bool retorno = fechamentoCaixa.FechamentoDoCaixa(caixaDinheiro);

           
            return true;
        }


        public bool SangriaCaixa(decimal valorAbertura, string funcionárioAbertura, string observacao)
        {
            var caixaDinheiro = new CaixaModel(
                true,
                "Saida",
                "Sangria Caixa",
                valorAbertura,
                DateTime.Now,
                funcionárioAbertura,
                observacao);

            var fechamentoCaixa = new FechamentoCaixa();
            bool retorno = fechamentoCaixa.FechamentoDoCaixa(caixaDinheiro);


            return true;
        }
    }
}
