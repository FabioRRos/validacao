using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.RelatoriosEImpressao
{
    internal class CabecalhoCupom
    {
        private string Centralizar(string texto, int largura = 43)
        {
            if (string.IsNullOrEmpty(texto))
                return string.Empty;

            if (texto.Length >= largura)
                return texto.Substring(0, largura);

            int espacos = (largura - texto.Length) / 2;
            return new string(' ', espacos) + texto;
        }

        public string CriaCabecalhoDoCupom()
        {
            var dados = new DadosEmpresaModel().DadosDoninho();

            string cabecalho =
$@"-----------------------------------------------
{Centralizar(dados.nomeFantasia.ToUpper())}
-----------------------------------------------

{Centralizar(dados.razaoSocial)}
{Centralizar("CNPJ: " + dados.cNPJ)}
{Centralizar(dados.endereco)}
{Centralizar(dados.cidade)}
{Centralizar("Contato: " + dados.contato)}
{Centralizar("NAO E UM DOCUMENTO FISCAL")}
-----------------------------------------------
Cliente: {dados.cliente}
Data: {dados.data:dd/MM/yyyy}
-----------------------------------------------";

            return cabecalho;
        }

    }
}
