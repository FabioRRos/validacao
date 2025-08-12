using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.RelatoriosEImpressao.CupomFiscal
{
    internal class ItensVendaCupom
    {

        public string CriaListaDeVendas(List<ListaProdutoVendidoModel> itensVenda)
        {
            StringBuilder retorno = new StringBuilder();

            // Cabeçalho

            retorno.AppendLine("Cod  Descricao                 Vlr Unit");
            retorno.AppendLine("-----------------------------------------------");

            foreach (var item in itensVenda)
            {
                int larguraLinha = 47;

                // Ajusta nome do produto para até 30 caracteres
                string nome = item.NomeProdutos.Length > 30 ? item.NomeProdutos.Substring(0, 30) : item.NomeProdutos;

                // Linha 1: Código (3), nome (30 máx), preço unitário (9)
                // Calcula espaço restante para nome
                string precoUnitario = $"{item.PrecoUnitario,9:C}";
                int espacoNome = larguraLinha - 5 - precoUnitario.Length; // 3 para código + 2 espaços
                nome = nome.PadRight(espacoNome);

                retorno.AppendLine($"{item.IdProdutos,-3}  {nome}{precoUnitario}");

                // Linha 2: Qtd x Unitário à esquerda e total à direita
                string parteEsquerda = $"{item.Quantidade} x {item.PrecoUnitario:C}";
                string parteDireita = $"{item.PrecoTotal:C}";
                int espacos = larguraLinha - parteEsquerda.Length - parteDireita.Length;
                espacos = espacos < 0 ? 0 : espacos;

                retorno.AppendLine($"{parteEsquerda}{new string(' ', espacos)}{parteDireita}");
            }

            retorno.AppendLine("-----------------------------------------------");

            return retorno.ToString();
        }



    }
}
