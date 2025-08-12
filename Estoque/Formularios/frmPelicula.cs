using Estoque.Model;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Formularios
{
    public partial class frmPelicula : Form
    {
        public (string,double) ValorRetornado { get; set; }
        public frmPelicula()
        {
            InitializeComponent();
        }


        private void frmPelicula_Load(object sender, EventArgs e)
        {
            this.Size = new Size(230, 350); // Tamanho fixo do form pro usuário não cagar a tela
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// trava o redimencionamento
            this.MaximizeBox = false; // e não deixa maximizar
            tbModelo.Text = string.Empty;
            tbPreco.Text = string.Empty;
            cbTipo.SelectedIndex = -1;
            cbCaracteristica.SelectedIndex = -1;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbTipoPelicula_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void btnRegistrar_Click(object sender, EventArgs e)
        {


            if (tbModelo.Text == "" || tbPreco.Text == "" || cbTipo.SelectedIndex < 0 || cbCaracteristica.SelectedIndex < 0)
            {
                MessageBox.Show("Itens vazios");
                return;
            }
            
            string precoFormatado = tbPreco.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            double precoFormatadoFinal = Convert.ToDouble(precoFormatado) / 100;
            PeliculaModel pelicula = new PeliculaModel(tbModelo.Text, cbTipo.Text, cbCaracteristica.Text, precoFormatadoFinal);

            DialogResult resultado =  MessageBox.Show($"Pelicula {pelicula.Modelo} de {pelicula.Tipo} {pelicula.Caracteristica} com preço: {pelicula.Preco:C}",
                "Confirmar item?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                string produto = $"Pelicula {pelicula.Modelo} de {pelicula.Tipo} {pelicula.Caracteristica}";

                ValorRetornado = (produto, pelicula.Preco);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                return;
            }
        }

        private PeliculaModel RetornaPelicula()
        {
         PeliculaModel pelicula = new PeliculaModel(tbModelo.Text, cbTipo.Text, cbCaracteristica.Text, double.Parse(tbPreco.Text));
         return pelicula;
        }

        private void tbPreco_TextChanged(object sender, EventArgs e)
        {
            // Remove R$, pontos e vírgulas
            string texto = tbPreco.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbPreco.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbPreco.SelectionStart = tbPreco.Text.Length;
        }

        private void tbModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbCaracteristica_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
