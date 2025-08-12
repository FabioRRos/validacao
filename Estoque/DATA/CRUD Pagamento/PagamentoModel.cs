using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model.CRUD_Pagamento
{
    internal class PagamentoModel
    {
        public int IdPagamento { get; set; }
        public int IdVenda { get; set; }
        public string TipoPagamento { get; set; }
        public decimal ValorPago { get; set; }
        public int Parcelas { get; set; }
        public decimal ValorParcela { get; set; }
        public DateTime DataPagamento { get; set; }

    }
}
