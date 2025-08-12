using Estoque.Model;
using Estoque.Model.CRUD_Pagamento;
using Estoque.Model.Normalizacao;
using Estoque.RelatoriosEImpressao.CupomFiscal;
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
    public partial class frmFechamentoVenda : Form
    {
        private List<ItemVendaModel> ItemVendaModelsEntrada { get; set; }
        ClienteModel clienteModel = new ClienteModel();
        VendaModel vendaModel = new VendaModel();
        PagamentoModel pagamentoModel = new PagamentoModel();
        RetornaListaFuncionarioModel retornaListaFuncionarioModel = new RetornaListaFuncionarioModel();
        

        //Esse cara é o valor final da venda
        decimal valorFinal = 0;
        decimal parcela = 0;
        decimal troco = 0;
        decimal valorComDesconto = 0;


        decimal somatoriaDeVendas = 0;

        public frmFechamentoVenda(List<ItemVendaModel> itemVendaModels)
        {
            InitializeComponent();
            ItemVendaModelsEntrada = itemVendaModels;



            foreach (var itens in ItemVendaModelsEntrada)
            {
                somatoriaDeVendas += itens.PrecoTotal;

            }


            LbValorTotal.Text = somatoriaDeVendas.ToString("C2");
            valorFinal = somatoriaDeVendas;
            
              
            valorComDesconto = valorFinal;
            lbTotalFinal.Text = valorComDesconto.ToString("C2");

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void frmFechamentoVenda_Load(object sender, EventArgs e)
        {
            CarregarFuncionarios();
            cbQuantidadeParcela.SelectedIndex = 0;
        }
        private List<FuncionarioModel> funcionarios = new List<FuncionarioModel>();
        public void CarregarFuncionarios()
        {
            funcionarios = retornaListaFuncionarioModel.RetornaListaFuncionário();
            cmbVendedor.Items.Clear();
            foreach (var funcionario in funcionarios)
            {
                cmbVendedor.Items.Add(funcionario.RetornaFuncionario().LoginFuncionario);
            }
        }

        private void cbAplicarDesconto_CheckedChanged(object sender, EventArgs e)
        {

            if (cbAplicarDesconto.Checked == true)
            {
                tbDesconto.Enabled = true;
            }
            else if (cbAplicarDesconto.Checked == false)
            {
                tbDesconto.Enabled = false;

            }

        }

        private void btIdentificar_Click(object sender, EventArgs e)
        {
            using (var frm = new frmBuscarClienteVenda())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    clienteModel = frm.RetornoSelecionado;
                    tbCPFCNPJ.Text = clienteModel.Cliente_CPF;
                    tbNomeCliente.Text = clienteModel.Cliente_Nome;
                }
                else
                {
                    MessageBox.Show("Nenhum cliente foi selecionado.");
                }
            }
        }

        private void tbDesconto_TextChanged(object sender, EventArgs e)
        {
            //  Remove R$, pontos e vírgulas
            string texto = tbDesconto.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbDesconto.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbDesconto.SelectionStart = tbDesconto.Text.Length;


            decimal valorFinal = somatoriaDeVendas - NormalizacaoDinheiro.NormalizarValor(tbDesconto.Text) ;
            if (valorFinal < 0)
            {
                MessageBox.Show("O desconto não pode ser maior que o valor total da venda.");
                tbDesconto.Text = "0,00";
                valorFinal = somatoriaDeVendas; // Reseta para o valor original
                
            }
            lbTotalFinal.Text = valorFinal.ToString("C2");
            valorComDesconto = valorFinal;

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbValorManual_CheckedChanged(object sender, EventArgs e)
        {
            if (cbValorManual.Checked == true)
            {
                tbValorParcela.Enabled = true;
            }
            else if (cbValorManual.Checked == false)
            {
                tbValorParcela.Enabled = false;

            }
        }

        private void cbbFormaPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbFormaPagamento.Text == "Credito")
            {
                cbQuantidadeParcela.Enabled = true;
                cbValorManual.Enabled = true;
                troco = 0;
                tbValorPago.Text = valorFinal.ToString("C2");
            }
            else if (cbbFormaPagamento.Text == "Dinheiro")
            {
                tbValorPago.Enabled = true;
            }

            else
            {
                cbQuantidadeParcela.Enabled = false;
                cbValorManual.Enabled = false;
                tbValorPago.Enabled = false;
                tbTroco.Text = "0,00";
                tbValorParcela.Text = valorFinal.ToString("C2");
                cbQuantidadeParcela.SelectedIndex = 0;
                troco = 0;
                tbValorPago.Text = valorFinal.ToString("C2");
            }
        }

        private void cbQuantidadeParcela_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbFormaPagamento.Text == "Credito")
            {
                parcela = somatoriaDeVendas / Convert.ToDecimal(cbQuantidadeParcela.Text);
                tbValorParcela.Text = parcela.ToString("C2");
            }
            else
            {
                tbValorParcela.Text = valorFinal.ToString("C2");
            }

        }

        private void tbValorPago_TextChanged(object sender, EventArgs e)
        {
            //  Remove R$, pontos e vírgulas
            string texto = tbValorPago.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbValorPago.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbValorPago.SelectionStart = tbValorPago.Text.Length;
            troco = NormalizacaoDinheiro.NormalizarValor(tbValorPago.Text) - NormalizacaoDinheiro.NormalizarValor(lbTotalFinal.Text);
            tbTroco.Text = troco.ToString("C2");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (troco < 0)
            {
                MessageBox.Show("O valor pago não pode ser menor que o valor total da venda.");
                tbValorPago.Text = "0,00";
                troco = 0; // Reseta para zero
                tbValorPago.Select();
            }



            // Atribuindo valor ao objeto instanciado *** VendaModel ***  
            vendaModel.Valor_venda = valorFinal;
            vendaModel.Data_venda = DateTime.Now;
            vendaModel.FormaPag_venda = cbbFormaPagamento.Text;
            foreach (var Vendedor in funcionarios)
            {
                if (Vendedor.LoginFuncionario == cmbVendedor.Text)
                {
                    vendaModel.Id_vendedor_venda = Vendedor.IdFuncionario;
                }
            }
            vendaModel.Valor_desconto = NormalizacaoDinheiro.NormalizarValor(tbDesconto.Text);
            vendaModel.Valor_final = valorComDesconto;

            MessageBox.Show("itens: " + ItemVendaModelsEntrada.Count + " - Valor Total: " + vendaModel.Valor_venda.ToString("C2") + " - Valor Final: " + vendaModel.Valor_final.ToString("C2"));
            MessageBox.Show("O cliente " + clienteModel.Cliente_Nome + " foi identificado com sucesso!");
            MessageBox.Show("O Vendedor " + cmbVendedor.Text + " foi selecionado com sucesso!");

        }
    }
}
