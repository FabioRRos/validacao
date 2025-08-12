using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    public class ClienteModel
    {
            public int IdCliente { get; set; }
            public string Cliente_Nome { get; set; }
            public string Cliente_CPF { get; set; }
            public string Cliente_Telefone { get; set; }
            public string Cliente_Celular { get; set; }
            public string Cliente_Rua { get; set; }
            public string Cliente_Numero { get; set; }
            public string Cliente_CEP { get; set; }
            public string Cliente_Bairro { get; set; }
            public string Cliente_Cidade { get; set; }
            public string Cliente_Estado { get; set; }
            public string Cliente_Pais { get; set; }
            public string Cliente_Email { get; set; }
            public decimal Cliente_ValorConta { get; set; }
        
    }

}
