using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class ListaProdutoVendidoModel
    {
        public int IdProdutos { get; set; }        // ID do produto
        public int Id_venda { get; set; }          // ID da venda associada
        public string NomeProdutos { get; set; }   // Nome do produto
        public string CodigoBarras { get; set; }   // Código de barras
        public decimal PrecoUnitario { get; set; } // Preço unitário
        public int Quantidade { get; set; }        // Quantidade vendida
        public decimal PrecoTotal { get; set; }    // Valor total (unitário x quantidade)
        public string Anotacao { get; set; }       // Observações adicionais
    }
}
