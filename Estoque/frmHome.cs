using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Estoque.Formularios;
using Estoque.Model;

namespace Estoque
{

    public partial class frmHome : Form
    {
        public frmHome()
        {
            InitializeComponent();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
        "Tem certeza que deseja fechar o programa?",
        "Confirmação",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
                                              );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
                // Fecha a aplicação
            }
        }
        private void frmHome_FormClosing(object sender, FormClosingEventArgs e)
        {
            var resultado = MessageBox.Show(
        "Tem certeza que deseja fechar o programa?",
        "Confirmação",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
                                            );

            if (resultado == DialogResult.Yes)
            {
                Application.Exit(); // Fecha a aplicação
            }
        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
;
        }

        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void frmHome_Load(object sender, EventArgs e)
        {


        }

        private bool StatusCaixa()
        {
            var statusCaixa =  new StatusCaixa();
            return statusCaixa.CaixaAberto();
        }

        private void produtosEGruposDeProdutosToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

   
        private void frmHome_FormClosing_1(object sender, FormClosingEventArgs e)
        {


        }

        private void frmHome_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void arquivoToolStripMenuItem_Click(object sender, EventArgs e)
        {


        }

        private void funcionárioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void produtoToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            frmPelicula pelicula = new frmPelicula();
            pelicula.Show();
        }

        private void cadastroManualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastro cadastro = new frmCadastro();
            cadastro.Show();
        }

        private void cadastroEmLoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmImportacaoLote importacao = new frmImportacaoLote();
            importacao.Show();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void cadernetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
       
        }

        private void capinhasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCapinhas frmCapinhas = new frmCapinhas();
            frmCapinhas.Show();
        }

        private void peliculaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPelicula frmPelicula = new frmPelicula();
            frmPelicula.Show();
        }

        private void novaVendaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(!StatusCaixa())
            {
                MessageBox.Show("Caixa fechado, abra o caixa para realizar vendas.");
                return;
            }
            frmVenda fmrvenda = new frmVenda();
            fmrvenda.Show();
        }

        private void alterarSenhaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFuncionario funcionario = new frmFuncionario();
            this.Hide();
            funcionario.Show();
        }

        private void clienteToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void novoClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadastroCliente cadastroCliente = new frmCadastroCliente();
            cadastroCliente.Show();
        }

        private void cadernetaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (!StatusCaixa())
            {
                MessageBox.Show("Caixa fechado, abra o caixa para realizar vendas.");
                return;
            }
            frmCaderneta frmCaderneta = new frmCaderneta();
            frmCaderneta.Show();
        }

        private void consultarVendasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRelatorioVendas frmRelatorioVendas = new frmRelatorioVendas();
            frmRelatorioVendas.Show();
            this.Visible = false; // Esconde o formulário atual
        }

        private void testeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCaixa frmCaixa = new frmCaixa();
            this.Hide();
            frmCaixa.Show();
        }

        private void vendaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void entradaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEntradaProdutoManual frmEntradaProdutoManual = new frmEntradaProdutoManual();
            frmEntradaProdutoManual.Show();
        }
    }
}
