using Estoque.Model;
using Estoque.Services.AcaoFrmFuncionario;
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
    public partial class frmCaixa : Form
    {
        public frmCaixa()
        {
            InitializeComponent();
        }
        private List<FuncionarioModel> funcionarios = new List<FuncionarioModel>();

        public void CarregarFuncionarios()
        {
            RetornaListaFuncionarioModel retornaListaFuncionarioModel = new RetornaListaFuncionarioModel();
            funcionarios = retornaListaFuncionarioModel.RetornaListaFuncionário();
            cbFuncionario.Items.Clear();
            foreach (var funcionario in funcionarios)
            {

                cbFuncionario.Items.Add(funcionario.LoginFuncionario);
                cbFuncionarioFechamento.Items.Add(funcionario.LoginFuncionario);
                cbFuncionarioSangria.Items.Add(funcionario.LoginFuncionario);
            }
        }

        private void frmCaixa_Load(object sender, EventArgs e)
        {

            this.Size = new Size(232, 489);
        
            CarregarFuncionarios();


        }

        private void tbSenha_TextChanged(object sender, EventArgs e)
        {
            tbSenha.UseSystemPasswordChar = true;
        }

        private bool ValidaUsuario(string usuario, string senha)
        {

            var login = new AlteraSenhaFuncionario();
            if (!login.ValidaLoginESenha(usuario, senha))
            {
                MessageBox.Show("Usuário ou senha invalida");
                return false;
            }

            else
                return true;
        }

        private void btConfirmarEntrada_Click(object sender, EventArgs e)
        {

            bool statusDoCaixaAtual = new StatusCaixa().CaixaAberto();

            if (statusDoCaixaAtual)
            {
                MessageBox.Show("Caixa já está aberto. Feche primeiro antes de seguir");
                                return;
            }

            if (cbFuncionario.Text == "" || tbValorEntrada.Text == "" ) 
            { 
                MessageBox.Show("Todos os campos são obrigatórios.");
                return;
            }

            string usuario = cbFuncionario.Text;
            string senha = tbSenha.Text;

           if (! ValidaUsuario(usuario, senha)) return;

            

       

            var caixaModel = new CaixaModel();
            decimal valorEntrada = Convert.ToDecimal(tbValorEntrada.Text.Replace("R$", "").Replace(",", "").Trim()) / 100;
            string observacao = rtbObservacao.Text;

            caixaModel.AberturaCaixa(valorEntrada, usuario, observacao);
         
            this.Close();
        }

        private void FecharForm()
        {

            frmHome home = new frmHome();
            home.Show();
        }

        private void tbValorEntrada_TextChanged(object sender, EventArgs e)
        {
            // Remove R$, pontos e vírgulas
            string texto = tbValorEntrada.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbValorEntrada.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbValorEntrada.SelectionStart = tbValorEntrada.Text.Length;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool statusDoCaixaAtual = new StatusCaixa().CaixaAberto();

            if (!statusDoCaixaAtual)
            {
                MessageBox.Show("Caixa já está Fechado. Abra primeiro antes de seguir");
                return;
            }


            if (cbFuncionarioFechamento.Text == "" || tbValorFechamento.Text == "")
            {
                MessageBox.Show("Todos os campos são obrigatórios.");
                return;
            }

            var usuario = cbFuncionarioFechamento.Text;
            var senha = tbSenhaFechamento.Text;
            if (!ValidaUsuario(usuario, senha)) return;        
            

            var caixaModel = new CaixaModel();
            decimal valorFechamento = Convert.ToDecimal(tbValorFechamento.Text.Replace("R$", "").Replace(",", "").Trim()) / 100;
            string observacao = rtbObservacaoFechamento.Text;

            caixaModel.FechamentoCaixa(valorFechamento, usuario, observacao);
           
            this.Close();
        }

        private void tbSenhaFechamento_TextChanged(object sender, EventArgs e)
        {
            tbSenhaFechamento.UseSystemPasswordChar = true;
        }

        private void tbValorFechamento_TextChanged(object sender, EventArgs e)
        {
            // Remove R$, pontos e vírgulas
            string texto = tbValorFechamento.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbValorFechamento.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbValorFechamento.SelectionStart = tbValorFechamento.Text.Length;
        }

        private void frmCaixa_FormClosing(object sender, FormClosingEventArgs e)
        {
            FecharForm();
        }

        private void tbSangriaValor_TextChanged(object sender, EventArgs e)
        {
            // Remove R$, pontos e vírgulas
            string texto = tbSangriaValor.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbSangriaValor.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbSangriaValor.SelectionStart = tbSangriaValor.Text.Length;
        }

        private void btConfirmarSangria_Click(object sender, EventArgs e)
        {



            bool statusDoCaixaAtual = new StatusCaixa().CaixaAberto();

            if (!statusDoCaixaAtual)
            {
                MessageBox.Show("Caixa está Fechado. Abra primeiro antes de seguir");
                return;
            }


            if (cbFuncionarioSangria.Text == "" || tbSangriaValor.Text == "")
            {
                MessageBox.Show("Todos os campos são obrigatórios.");
                return;
            }

            var usuario = cbFuncionarioSangria.Text;
            var senha = tbSenhaSangria.Text;
            if (!ValidaUsuario(usuario, senha)) return;


            var caixaModel = new CaixaModel();
            decimal valorSangria = Convert.ToDecimal(tbSangriaValor.Text.Replace("R$", "").Replace(",", "").Trim()) / 100;
            string observacao = rtbObservacaoFechamento.Text;

            caixaModel.SangriaCaixa(valorSangria, usuario, observacao);

            this.Close();
        }
    }
}
