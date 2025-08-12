using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Model
{
    internal class CapasModel
    {
        public CapasModel(string modelo, string material, string descricao, double preco)
        {
            Modelo = modelo;
            Material = material;
            Descricao = descricao;
            Preco = preco;
        }

        public string Modelo { get; set; }
        public string Material { get; set; }
        public string Descricao { get; set; }
        public double Preco { get; set; }

   

         public void RetornaCapinha(CapasModel capinha)
            {
                string produto = $"Capinha {capinha.Modelo} de {capinha.Material} {capinha.Descricao}";
                double preco = capinha.Preco;
                //return (produto, preco);   
                MessageBox.Show($"Produto: {produto} com preço: {preco:C}");
            }
    } 
}


