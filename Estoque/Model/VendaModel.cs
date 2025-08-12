using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class VendaModel
    {
        public VendaModel()
        {

   
        }

        public VendaModel(int id_cliente_venda, decimal valor_venda, DateTime data_venda, string formaPag_venda, int id_vendedor_venda, string obs_venda)
        {
            Id_cliente_venda = id_cliente_venda;
            Valor_venda = valor_venda;
            Data_venda = data_venda;
            FormaPag_venda = formaPag_venda;
            Id_vendedor_venda = id_vendedor_venda;
            Obs_venda = obs_venda;
        }

        public VendaModel(int id_cliente_venda, decimal valor_venda, DateTime data_venda, string formaPag_venda, int id_vendedor_venda, string obs_venda, decimal valor_desconto, decimal valor_final)
        {
            Id_cliente_venda = id_cliente_venda;
            Valor_venda = valor_venda;
            Data_venda = data_venda;
            FormaPag_venda = formaPag_venda;
            Id_vendedor_venda = id_vendedor_venda;
            Obs_venda = obs_venda;
            Valor_desconto = valor_desconto;
            Valor_final = valor_final;
        }

        public int Id_cliente_venda { get; set; }
        public decimal Valor_venda { get; set; }
        public DateTime Data_venda { get; set; }
        public string FormaPag_venda { get; set; }
        public int Id_vendedor_venda { get; set; }
        public string Obs_venda { get; set; }
        public decimal Valor_desconto { get; set; }
        public decimal Valor_final { get; set; }


        public List<VendaModel> ListaVendas = new List<VendaModel>();



        public void AdicionarVenda(VendaModel venda)
        {
            ListaVendas.Add(venda);
        }

    }
}
