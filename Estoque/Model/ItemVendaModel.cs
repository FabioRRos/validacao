using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    public class ItemVendaModel
    {

        public int IdItemVenda { get; set; }      
        public int IdProdutos { get; set; }      
        public int Id_venda { get; set; }         
        public string NomeProdutos { get; set; }   
        public string CodigoBarras { get; set; }   
        public decimal PrecoUnitario { get; set; }
        public int Quantidade { get; set; }        
        public decimal PrecoTotal { get; set; }    
        public string Anotacao { get; set; }       
    }

}

