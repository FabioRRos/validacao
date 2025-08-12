using Estoque.Services.AcaoFrmRelatorioVenda;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Formularios
{
    public partial class frmRelatorioVendas : Form
    {
        public frmRelatorioVendas()
        {
            InitializeComponent();
        }

        private void frmRelatorioVendas_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1220, 570);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            mtbDataInicio.Text = DateTime.Now.AddDays(-30).ToString("dd/MM/yyyy");
            mtbDataFinal.Text = DateTime.Now.ToString("dd/MM/yyyy");
            cboxVendedor.SelectedIndex = 0;

        }

        private void frmRelatorioVendas_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmHome home = new frmHome();
            home.Show();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // validando os campos de data.

            bool validaCampodata =  ValidaDataEntrada();
            if (!validaCampodata) return;
            PreencherGridVendas();
            Somagrid();

        }
        string dataInicioSQL;
        string dataFinalSQL;
        DataTable dt;

        public void PreencherGridVendas()
        {
            int idFuncionario = cboxVendedor.SelectedIndex;
            switch (cboxVendedor.Text)
            {
                case"Todos":idFuncionario = -1; break;
                case "FabioRos": idFuncionario = 1; break;
                case "AlineUlian": idFuncionario = 2; break;
                default: idFuncionario = -1; break;

            }

            PreencheGripVendas preencheGripVendas = new PreencheGripVendas(dataInicioSQL, dataFinalSQL, idFuncionario);
            dt = preencheGripVendas.GridRelatorio();

            dgRelatorioVendas.AutoGenerateColumns = true; 
            dgRelatorioVendas.DataSource = dt;

            // Oculta o Id_cliente_venda, se quiser
            if (dgRelatorioVendas.Columns.Contains("Id_cliente_venda"))
            {
                dgRelatorioVendas.Columns["Id_cliente_venda"].Visible = false;

            }
            dgRelatorioVendas.Columns["Id_venda"].HeaderText = "Id";
            dgRelatorioVendas.Columns["NomeCliente"].HeaderText = "Cliente";
            dgRelatorioVendas.Columns["NomeVendedor"].HeaderText = "Vendedor";
            dgRelatorioVendas.Columns["Valor_venda"].HeaderText = "Valor Venda";
            dgRelatorioVendas.Columns["Valor_desconto"].HeaderText = "Desconto";
            dgRelatorioVendas.Columns["Valor_final"].HeaderText = "Total com Desconto";
            dgRelatorioVendas.Columns["Data_venda"].HeaderText = "Data da Venda";
            dgRelatorioVendas.Columns["Id_vendedor_venda"].HeaderText = "Vendedor";
            dgRelatorioVendas.Columns["FormaPag_venda"].HeaderText = "Forma de Pagamento";
            dgRelatorioVendas.Columns["Obs_venda"].HeaderText = "Observação";
            dgRelatorioVendas.Columns["Id_vendedor_venda"].Visible = false;

            dgRelatorioVendas.Columns["NomeCliente"].DisplayIndex = 2;
            dgRelatorioVendas.Columns["NomeVendedor"].DisplayIndex = 3;
            dgRelatorioVendas.Columns["Valor_venda"].DisplayIndex = 4;
            dgRelatorioVendas.Columns["Valor_desconto"].DisplayIndex = 5;
            dgRelatorioVendas.Columns["Valor_final"].DisplayIndex = 6;
            dgRelatorioVendas.Columns["Obs_venda"].DisplayIndex = 10;

        }



        public void Somagrid()
        {
            decimal somaGridValorFinal;
            decimal somaGridValorFinalDinheiro = 0;
            decimal somaGridValorFinalDebito = 0;
            decimal somaGridValorFinalCredito = 0;
            decimal somaGridValorFinalCaderneta = 0;
            decimal somaGridValorFinalPix = 0;
            decimal somaGridValorFinalCheque = 0;

            somaGridValorFinal = 0;
            foreach (DataGridViewRow row in dgRelatorioVendas.Rows)
            {
                decimal valor;
                decimal valorDebito;
                decimal valorDinheiro;
                decimal valorCredito;
                decimal valorCaderneta;
                decimal valorPix;
                decimal valorCheque;
                if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valor))
                {
                    somaGridValorFinal += valor;

                    if (row.Cells["FormaPag_venda"].Value.ToString() == "Dinheiro")
                    {
                        if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valorDinheiro))
                        {
                            somaGridValorFinalDinheiro += valorDinheiro;
                        }
                    }
                    if (row.Cells["FormaPag_venda"].Value.ToString() == "Credito")
                    {
                        if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valorCredito))
                        {
                            somaGridValorFinalCredito += valorCredito;
                        }
                    }
                    if (row.Cells["FormaPag_venda"].Value.ToString() == "Caderneta")
                    {
                        if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valorCaderneta))
                        {
                            somaGridValorFinalCaderneta += valorCaderneta;
                        }
                    }
                    if (row.Cells["FormaPag_venda"].Value.ToString() == "Pix")
                    {
                        if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valorPix))
                        {
                            somaGridValorFinalPix += valorPix;
                        }
                    }
                    if (row.Cells["FormaPag_venda"].Value.ToString() == "Cheque")
                    {
                        if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valorCheque))
                        {
                            somaGridValorFinalCheque += valorCheque;
                        }
                    }
                    if (row.Cells["FormaPag_venda"].Value.ToString() == "Debito")
                    {
                        if (decimal.TryParse(row.Cells["Valor_final"].Value.ToString(), out valorDebito))
                        {
                            somaGridValorFinalDebito += valorDebito;
                        }
                    }
                }
            }
            lbDinheiro.Text = $"{somaGridValorFinalDebito:C2}";
            lbTotalVenda.Text = $"{somaGridValorFinal:C2}";
            lbCredito.Text = $"{somaGridValorFinalCredito:C2}";
            lbCaderneta.Text = $"{somaGridValorFinalCaderneta:C2}";
            lbPix.Text = $"{somaGridValorFinalPix:C2}";
            lbCheque.Text = $"{somaGridValorFinalCheque:C2}";
            lbDebito.Text = $"{somaGridValorFinalDinheiro:C2}";

            lbVendedor.Text = cboxVendedor.Text == "Todos" ? "Todos os Vendedores" : cboxVendedor.Text;

        }

        public bool ValidaDataEntrada()
        {
            // validando o mask de data
           
            if (!DateTime.TryParseExact(mtbDataInicio.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataInicio))
            {
                MessageBox.Show("Data de início inválida. Por favor, insira uma data válida no formato dd/MM/yyyy.",
                                "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!DateTime.TryParseExact(mtbDataFinal.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataFinal))
            {
                MessageBox.Show("Data final inválida. Por favor, insira uma data válida no formato dd/MM/yyyy.",
                                "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (dataInicio > dataFinal)
            {
                MessageBox.Show("Data de início não pode ser maior que a data final.",
                                "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            dataInicioSQL = dataInicio.ToString("yyyy-MM-dd");
            dataFinalSQL = dataFinal.ToString("yyyy-MM-dd");



            return true;

        }

        private void lbTotalVenda_Click(object sender, EventArgs e)
        {

        }

        private void cbCliente_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCliente.Checked)
            {
                dgRelatorioVendas.Columns["NomeCliente"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["NomeCliente"].Visible = false;
            }
           
        }

        private void cbValorVenda_CheckedChanged(object sender, EventArgs e)
        {
            if (cbValorVenda.Checked)
            {
                dgRelatorioVendas.Columns["Valor_venda"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["Valor_venda"].Visible = false;
            }
        }

        private void cbDesconto_CheckedChanged(object sender, EventArgs e)
        {
            if (cbDesconto.Checked)
            {
                dgRelatorioVendas.Columns["Valor_desconto"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["Valor_desconto"].Visible = false;
            }

        }

        private void cbTotalComDesconto_CheckedChanged(object sender, EventArgs e)
        {
            if (cbTotalComDesconto.Checked)
            {
                dgRelatorioVendas.Columns["Valor_final"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["Valor_final"].Visible = false;
            }

        }

        private void cbData_CheckedChanged(object sender, EventArgs e)
        {
            if (cbData.Checked)
            {
                dgRelatorioVendas.Columns["Data_venda"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["Data_venda"].Visible = false;
            }
        }

        private void cbVendedor_CheckedChanged(object sender, EventArgs e)
        {
            if (cbVendedor.Checked)
            {
                dgRelatorioVendas.Columns["Id_vendedor_venda"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["Id_vendedor_venda"].Visible = false;
            }
        }

        private void cbFormaPagamento_CheckedChanged(object sender, EventArgs e)
        {
            if (cbFormaPagamento.Checked)
            {
                dgRelatorioVendas.Columns["FormaPag_venda"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["FormaPag_venda"].Visible = false;
            }
        }

        private void cbObs_CheckedChanged(object sender, EventArgs e)
        {
            if (cbObs.Checked)
            {
                dgRelatorioVendas.Columns["Obs_venda"].Visible = true;
            }
            else
            {
                dgRelatorioVendas.Columns["Obs_venda"].Visible = false;
            }
        }
    }
}
