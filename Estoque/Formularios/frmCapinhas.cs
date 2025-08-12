using Estoque.Model;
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
    public partial class frmCapinhas : Form
    {
        public (string, double) ValorRetornado { get; set; }

        public frmCapinhas()
        {
            InitializeComponent();
        }

        private void frmCapinhas_Load(object sender, EventArgs e)
        {
            this.Size = new Size(230, 350); // Tamanho fixo do form pro usuário não cagar a tela
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// trava o redimencionamento
            this.MaximizeBox = false; // e não deixa maximizar

            tbModelo.Text = string.Empty;
            tbPreco.Text = string.Empty;
            cbTipo.SelectedIndex = -1;
            cbCaracteristica.SelectedIndex = -1;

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


            CapasModel capinha = new CapasModel(tbModelo.Text, cbTipo.Text, cbCaracteristica.Text, precoFormatadoFinal);

            DialogResult resultado = MessageBox.Show($"Pelicula {capinha.Modelo} de {capinha.Material} {capinha.Descricao} com preço: {capinha.Preco:C}",
                "Confirmar item?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                string produto = $"Pelicula {capinha.Modelo} de {capinha.Material} {capinha.Descricao}";

                ValorRetornado = (produto, capinha.Preco);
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
    }
}
