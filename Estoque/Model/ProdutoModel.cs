using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class ProdutoModel
    {
        public int IdProdutos { get; set; }
        public string NomeProduto { get; set; }
        public string CodigoBarras { get; set; }
        public string Grupo { get; set; }
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }
        public string Anotacao { get; set; }
    }
}
