using Estoque.Model;
using Estoque.Services.AcaoFrmCaderneta;
using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;




namespace Estoque.Formularios
{
    public partial class frmCaderneta : Form
    {

        public DataTable dt = new DataTable();
        public frmCaderneta()
        {
            InitializeComponent();
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbCPF_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbNome_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbID_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void blNomeCliente_Click(object sender, EventArgs e)
        {

        }

        private List<FuncionarioModel> funcionarios = new List<FuncionarioModel>();

        public void CarregarFuncionarios()
        {
            RetornaListaFuncionarioModel retornaListaFuncionarioModel = new RetornaListaFuncionarioModel();
            funcionarios = retornaListaFuncionarioModel.RetornaListaFuncionário();
            cmbVendedor.Items.Clear();
            foreach (var funcionario in funcionarios)
            {
                cmbVendedor.Items.Add(funcionario.RetornaFuncionario().LoginFuncionario);
            }
        }

        private void frmCaderneta_Load(object sender, EventArgs e)
        {
            AtualizaGrid();
           
            this.Size = new Size(1151, 656); // Tamanho fixo do form pro usuário não cagar a tela
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// trava o redimencionamento
            this.MaximizeBox = false; // e não deixa maximizar

        }

        public void AtualizaGrid()
        {

            try
            {
                var buscaGrids = new PreencheGridClientesCaderneta();
                dgClientesCadeneta.DataSource = buscaGrids.GridCliente();

                dgClientesCadeneta.Columns["IdCliente"].HeaderText = "Id";
                dgClientesCadeneta.Columns["cliente_Nome"].HeaderText = "Nome";
                dgClientesCadeneta.Columns["cliente_CPF"].HeaderText = "CPF";
                CarregarFuncionarios();
            }
            catch (Exception)
            {
                MessageBox.Show("COCLI0003 - Erro ao conectar ao banco de dados");
            }




        }

        private void button1_Click(object sender, EventArgs e)
        {


        }


        public bool AtualizarGridListaCaderneta()
        {

            string idCliente = "";
            string valorBusca;
            if (cbCPF.Checked == true)
            {
                valorBusca = new string(mtbClienteCaderneta.Text.Where(char.IsDigit).ToArray());
            }
            else
            {
                valorBusca = mtbClienteCaderneta.Text;

            }



            if (valorBusca == "")
            {
                MessageBox.Show("Campo obrigatório vazio");
                return false;
            }
            string tabela = "CPF";

            if (cbCPF.Checked) tabela = "CPF";
            if (cbNome.Checked) tabela = "NOME";
            if (cbID.Checked) tabela = "ID";
            
            try
            {
                var buscaGridsClienteDevedor = new PreencherGridClienteDevedor();
                dt = buscaGridsClienteDevedor.GridClienteDevedor(tabela, valorBusca);
                dgvListaCaderneta.DataSource = dt;
                dgvListaCaderneta.Columns["IdTransacao"].HeaderText = "Id da Transação";
                dgvListaCaderneta.Columns["IdCliente"].Visible = false;
                dgvListaCaderneta.Columns["NomeCliente"].HeaderText = "Nome";
                dgvListaCaderneta.Columns["CPF_CNPJCliente"].HeaderText = "CPF/CNPJ";
                dgvListaCaderneta.Columns["ValorTransacao"].HeaderText = "Valor da transação";
                dgvListaCaderneta.Columns["ValorTransacao"].DefaultCellStyle.Format = "C2"; // Formata o preço como moeda
                dgvListaCaderneta.Columns["TipoTransacao"].HeaderText = "Tipo da movimentação";
                dgvListaCaderneta.Columns["DataTransacao"].HeaderText = "Data da transação";
                dgvListaCaderneta.Columns["OBSTransacao"].HeaderText = "Obs:";
                idCliente = dt.Rows[0]["IdCliente"].ToString();
            }
            catch (Exception)
            {
             
                return false;
            }


            try
            {
                var buscaGridsVendasCliente = new PreencherGridClienteDevedor();
                var dt2 = buscaGridsVendasCliente.GridClienteDevedor("IDVendas", idCliente);
                dgMovimentacao.DataSource = dt2;
                dgMovimentacao.Columns["Id_Venda"].Visible = false;
                dgMovimentacao.Columns["Id_cliente_venda"].Visible = false;
                dgMovimentacao.Columns["Valor_final"].HeaderText = "Valor da compra";
                dgMovimentacao.Columns["Valor_venda"].DefaultCellStyle.Format = "C2"; // Formata o preço como moeda
                dgMovimentacao.Columns["Data_venda"].HeaderText = "Data da compra";
                dgMovimentacao.Columns["FormaPag_venda"].HeaderText = "Forma de pagamento";
                dgMovimentacao.Columns["Id_vendedor_venda"].Visible = false;
                dgMovimentacao.Columns["Obs_venda"].Visible = false;
                dgMovimentacao.Columns["Valor_desconto"].Visible = false;
                dgMovimentacao.Columns["Valor_venda"].Visible = false;
            }
            catch (Exception)
            {
                MessageBox.Show("COCLI0004 - Erro ao conectar ao banco de dados");
                return false;
            }
            return true;

        }


        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private bool calculoDevedor()
        {
            decimal totalMarcou = totalMarcado();
            decimal totalPagou = totalPago();

            if (totalMarcou == 0 && totalPagou == 0)
            {

                return false;
            }

            else
            {


                // tbSomaDivida.Text = (totalMarcou- totalPagou).ToString();
                tbSomaDivida.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", (totalMarcou - totalPagou));
                tbSomaDividaB.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", (totalMarcou - totalPagou));
                return true;

            }

        }


        private void SalvarPagamento()
        {
            try
            {
                int idCliente = 0;
                string nome = "";
                string cpf = "";
                DateTime data = DateTime.MinValue;
                string obs = "";
                string atendente = "";


                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    idCliente = Convert.ToInt32(row["IdCliente"]);
                    nome = row["NomeCliente"].ToString();
                    cpf = row["CPF_CNPJCliente"].ToString();
                    data = Convert.ToDateTime(row["DataTransacao"]);
                    obs = cbFormaPagamento.Text;
                    atendente = cmbVendedor.Text;

                }
                decimal valor = Convert.ToDecimal(tbValorPagamento.Text.Replace("R$", "").Replace(",", "").Trim());
                string tipo = "pagou";


                CadernetaCliente caderneta = new CadernetaCliente(idCliente, nome, cpf, valor/100, tipo, data, obs, atendente);

                SalvarPagamentoCaderneta salvarPagamentoCaderneta = new SalvarPagamentoCaderneta();
                salvarPagamentoCaderneta.SalvarPagamentoSaldoDevedor(caderneta);

            }
            catch (Exception ex)
            {
                MessageBox.Show("COCLI0001 -  Erro ao salvar");
            }
        }


        private void button1_Click_1(object sender, EventArgs e)
        {
           
            btCancelar.Enabled = true;
            btPagamento.Enabled = false;
            tbValorPagamento.Enabled = true;
            btnCalcular.Enabled = true;
            


        }
        private void AcaoApenasCancelar()
        {
            tbSomaDividaB.Text = string.Empty;
            tbSomaDivida.Text = string.Empty;
            dgvListaCaderneta.DataSource = null;
            dgMovimentacao.DataSource = null;
            LimparPesquisa();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            estadoInicialBotõesAtualizaDivida();
            AcaoApenasCancelar();
        }

        private void estadoInicialBotõesAtualizaDivida()
        {
            //Estado inicial dos botões.
            btSalvar.Enabled = false;
            btPagamento.Enabled = true;
            tbValorPagamento.Enabled = false;
            tbMovimentacaoCleinte.Enabled = false;
            gpbPesquisa.Enabled = true;


            // texto inicial dos botões;

            tbValorPagamento.Text = string.Empty;
            tbdivitaResultante.Text = string.Empty;

        }

        private void btSalvar_Click(object sender, EventArgs e)
        {

            bool loginok = false;

            using (frmConfirmaUsuárioAcesso loginRetonro = new frmConfirmaUsuárioAcesso())
            {
                if (cbFormaPagamento.Text == "")
                {
                    MessageBox.Show("Forma de pagamento não informada", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                loginRetonro.Usuario = cmbVendedor.Text;

                loginRetonro.ShowDialog();

                loginok = loginRetonro.ValorRetornado;


                if (loginok == false)
                {
                    MessageBox.Show("Usuário ou senha invalida!!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }


            cbFormaPagamento.Enabled = false;
            btSalvar.Enabled = false;
            btCancelar.Enabled = false;
            btPagamento.Enabled = true;

            DialogResult resultado = MessageBox.Show(
"Confirma pagamento?\nNão será possivel alterar posteriormente!",
"Confirmação",
MessageBoxButtons.YesNo,
MessageBoxIcon.Warning
);

            if (resultado == DialogResult.Yes)
            {
                SalvarPagamento();
//AtualizarGridListaCaderneta();

                tbMovimentacaoCleinte.Enabled = false;
                gpbPesquisa.Enabled = true;
                AcaoApenasCancelar();

            }

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
           var devedor = Convert.ToDecimal(tbSomaDividaB.Text.Replace("R$", "").Replace(",", "").Trim());
            



            decimal valorPago = 0;
            try 
            { 
                 valorPago = Convert.ToDecimal(tbValorPagamento.Text.Replace("R$", "").Replace(",", "").Trim()); 
            }
            catch
            {
                MessageBox.Show("INF02 - O valor digitado está invalido.");
            }

            if (devedor < valorPago)
            {
                btSalvar.Enabled = false;
                MessageBox.Show("INF03 - O valor pago é maior que o valor da divida.");
                return;
            }


            decimal subitracao = 0;

            subitracao =  totalMarcado() - ((totalPago() + (valorPago/100)));
            tbdivitaResultante.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", subitracao);

            btSalvar.Enabled = true;
        }

        private void tbSomaDividaB_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbSomaDivida_TextChanged(object sender, EventArgs e)
        {

        }



        private decimal totalMarcado()
        {

            decimal totalMarcou = dt.AsEnumerable()
            .Where(row => row.Field<string>("TipoTransacao") == "marcou")
            .Sum(row => row.Field<decimal>("ValorTransacao"));

            return totalMarcou;

        }


        private decimal totalPago()
        {
            decimal totalPagou = dt.AsEnumerable()
    .Where(row => row.Field<string>("TipoTransacao") == "pagou")
    .Sum(row => row.Field<decimal>("ValorTransacao"));
            return totalPagou;
        }

        private void tbValorPagamento_TextChanged(object sender, EventArgs e)
        {

            // Remove R$, pontos e vírgulas
            string texto = tbValorPagamento.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbValorPagamento.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbValorPagamento.SelectionStart = tbValorPagamento.Text.Length;

        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            bool retorno = true;

            retorno = AtualizarGridListaCaderneta();
            if (!retorno) return;

             retorno = calculoDevedor();

            if (retorno)
            {
                estadoInicialBotõesAtualizaDivida();
                tbMovimentacaoCleinte.Enabled = true;
                gpbPesquisa.Enabled = false;
               

            }
            else
            {
                MessageBox.Show("INF01 - Não há divida. Os valores estão zerados.\nVerificar na tabela abaixo");
            }


        }
        private void LimparPesquisa()
        {
            cbCPF.Checked = true;
            cbNome.Checked = false;
            cbID.Checked = false;
            lbIdentificacaoCliente.Text = "CPF do cliente";
            mtbClienteCaderneta.Mask = "000.000.000-00";
            mtbClienteCaderneta.Text = string.Empty;

        }

        private void BtLimpar_Click(object sender, EventArgs e)
        {
            LimparPesquisa();
        }

        private void cbCPF_CheckedChanged_1(object sender, EventArgs e)
        {

            if (cbCPF.Checked == true)
            {
                cbNome.Checked = false;
                cbID.Checked = false;
                lbIdentificacaoCliente.Text = "CPF do cliente";
                mtbClienteCaderneta.Mask = "000.000.000-00";
            }
        }

        private void cbNome_CheckedChanged_1(object sender, EventArgs e)
        {

            if (cbNome.Checked == true)
            {
                cbCPF.Checked = false;
                cbID.Checked = false;
                lbIdentificacaoCliente.Text = "Nome do cliente";
                mtbClienteCaderneta.Mask = string.Empty;

            }

        }

        private void cbID_CheckedChanged_1(object sender, EventArgs e)
        {

            if (cbID.Checked == true)
            {
                cbCPF.Checked = false;
                cbNome.Checked = false;
                lbIdentificacaoCliente.Text = "Id do cliente";
                mtbClienteCaderneta.Mask = string.Empty;
            }

        }

        private void mtbClienteCaderneta_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {



        }

        private void btCancelarResumo_Click(object sender, EventArgs e)
        {
            estadoInicialBotõesAtualizaDivida();
            AcaoApenasCancelar();
        }

        private void tbFiltro_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvListaCaderneta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgClientesCadeneta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgClientesCadeneta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            estadoInicialBotõesAtualizaDivida();
            AcaoApenasCancelar();
            string coringa = string.Empty;
            cbCPF.Checked = true;

            if (e.RowIndex >= 0) // Garante que não seja o cabeçalho
            {

                DataGridViewRow row = dgClientesCadeneta.Rows[e.RowIndex];
               
                // Captura o valor da coluna "CPF"
                 coringa = row.Cells["cliente_CPF"].Value?.ToString();

                // Define no MaskedTextBox
                mtbClienteCaderneta.Text = coringa;
                textBox1.Text = coringa;
            }

        }

        private void dgMovimentacao_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgMovimentacao_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string coringa = string.Empty;

            if (e.RowIndex >= 0) // Garante que não seja o cabeçalho
            {

                DataGridViewRow row = dgMovimentacao.Rows[e.RowIndex];

                // Captura o valor da coluna "CPF"
                coringa = row.Cells["Id_Venda"].Value?.ToString();

                
            }

            try
            {
                var buscaGridsItensVendidos = new PreencherGridClienteDevedor();
                var dt3 = buscaGridsItensVendidos.GridClienteDevedor("IdItensVenda", coringa);
                dgItensDaVenda.DataSource = dt3;

                dgItensDaVenda.Columns["IdItemVenda"].Visible = false;
                dgItensDaVenda.Columns["Id_venda"].Visible = false;
                dgItensDaVenda.Columns["IdProdutos"].Visible = false;
                dgItensDaVenda.Columns["NomeProdutos"].HeaderText = "Produto";
                dgItensDaVenda.Columns["CodigoBarras"].Visible = false;
                dgItensDaVenda.Columns["PrecoUnitario"].HeaderText = "Preço Unitário";
                dgItensDaVenda.Columns["PrecoUnitario"].DefaultCellStyle.Format = "C2";
                dgItensDaVenda.Columns["Quantidade"].HeaderText = "Qtd";
                dgItensDaVenda.Columns["PrecoTotal"].Visible = false;
                dgItensDaVenda.Columns["Anotacao"].Visible = false;

            }
            catch (Exception)
            {
                MessageBox.Show("COCLI0005 - Erro ao conectar ao banco de dados");
            }

        }
    }
}
