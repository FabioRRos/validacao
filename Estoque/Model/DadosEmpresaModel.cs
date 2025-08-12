using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class DadosEmpresaModel
    {
        public string nomeFantasia { get; set; }
        public string razaoSocial { get; set; }
        public string cNPJ { get; set; }
        public string endereco { get; set; }
        public string cidade { get; set; }
        public string contato { get; set; }
        public string cliente { get; set; }
        public DateTime data { get; set; }

        public DadosEmpresaModel DadosDoninho()
        {
            var dados = new DadosEmpresaModel();
            dados.nomeFantasia = "Doninho Acessorio";
            dados.razaoSocial = "Barbara Rayelem Morgues Barreto";
            dados.cNPJ = "52.737.716/0001-70";
            dados.endereco = "Rua Barao do Rio Branco, 703 - Centro.";
            dados.cidade = "Pirajui - SP, 16.600-001";
            dados.contato = "14 99772-4891";
            dados.cliente = "FabioRos";
            dados.data = DateTime.Now.Date;
            return dados;
        }

    }
}
