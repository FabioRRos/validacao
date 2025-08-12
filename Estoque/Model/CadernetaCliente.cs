using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model
{
    internal class CadernetaCliente
    {
        public CadernetaCliente(int idCliente, string nomeCliente, string cPF_CNPJCliente, decimal valorTransacao, string tipoTransacao, DateTime dataTransacao, string oBSTransacao)
        {
            IdCliente = idCliente;
            NomeCliente = nomeCliente;
            CPF_CNPJCliente = cPF_CNPJCliente;
            ValorTransacao = valorTransacao;
            TipoTransacao = tipoTransacao;
            DataTransacao = dataTransacao;
            OBSTransacao = oBSTransacao;
        }
        public CadernetaCliente(int idCliente, string nomeCliente, string cPF_CNPJCliente, decimal valorTransacao, string tipoTransacao, DateTime dataTransacao, string oBSTransacao, string atendente)
        {
            IdCliente = idCliente;
            NomeCliente = nomeCliente;
            CPF_CNPJCliente = cPF_CNPJCliente;
            ValorTransacao = valorTransacao;
            TipoTransacao = tipoTransacao;
            DataTransacao = dataTransacao;
            OBSTransacao = oBSTransacao;
            Atendente = atendente;
        }

        public int IdCliente { get; set; }            
        public string NomeCliente { get; set; }       
        public string CPF_CNPJCliente { get; set; }   
        public decimal ValorTransacao { get; set; }   
        public string TipoTransacao { get; set; }     // Tipo: "marcou","pagou"
        public DateTime DataTransacao { get; set; }   
        public string OBSTransacao { get; set; }     
        public string Atendente { get; set; }

    }
}
