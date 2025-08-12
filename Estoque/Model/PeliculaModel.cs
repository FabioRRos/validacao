using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Model
{
    internal class PeliculaModel
    {
        public PeliculaModel(string modelo, string tipo, string caracteristica, double preco)
        {
            Modelo = modelo;
            Tipo = tipo;
            Caracteristica = caracteristica;
            Preco = preco;
        }

        public string Modelo { get; set; }
        public string Tipo { get; set; }
        public string Caracteristica { get; set; }
        public double Preco { get; set; }

        public  void RetornaPelicula(PeliculaModel pelicula)
        {
            //(string,double)
            string produto = $"Pelicula {pelicula.Modelo} de {pelicula.Tipo} {pelicula.Caracteristica}";
            double preco = pelicula.Preco;
            //return (produto, preco);   

            MessageBox.Show($"Produto: {produto} com preço: {preco:C}");

        }

    }
}
