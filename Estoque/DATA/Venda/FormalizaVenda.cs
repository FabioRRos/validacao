using Estoque.Model;
using Estoque.Model.CRUD_Pagamento;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.DATA.Venda
{
    internal class FormalizaVenda
    {
        // Aqui tenho o objeto da venda
        public VendaModel VendaModel { get; set; }
        // Aqui tenho a lista de itens da venda
        public List<ItemVendaModel> ItemVendaModels { get; set; }
        //Aqui eu tenho a forma de pagamento
        public PagamentoModel PagamentoModel { get; set; }
        //Aqui eu tenho o funcionario que realizou a venda
        public FuncionarioModel FuncionarioModel { get; set; }


    }
}
