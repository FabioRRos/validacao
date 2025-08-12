using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Services.AcaoFrmCadastro
{
    internal class GerarCodigoDeBarras
    {
        
        public string GeraCodigo()
        {
            bool retorno;
            string codigoGerado;
            Random _random = new Random();
            var buscaCodigo = new SelectModel();
            do
            {
                codigoGerado = $"{_random.Next(10000, 99999)}{_random.Next(10000, 99999)}";
                
                retorno = buscaCodigo.SelectColunaWhere(codigoGerado);
            } while (retorno == false);

            return codigoGerado;
        }

    }
}
