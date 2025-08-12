using Estoque.Model;
using Estoque.Services.AcaoFrmVendas;
using Estoque.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Configuration;
using MySqlX.XDevAPI;
using Estoque.Services.AcaoFrmCaderneta;
using System.Xml.Linq;
using System.Diagnostics.Eventing.Reader;
using Google.Protobuf.WellKnownTypes;
using System.Data;
using Estoque.RelatoriosEImpressao;
using Estoque.RelatoriosEImpressao.CupomFiscal;
using Estoque.Model.CRUD_Pagamento;
using Estoque.Model.Normalizacao;
using System.Security.Cryptography.X509Certificates;

namespace Estoque.Formularios
{
    public partial class frmVenda : Form
    {

        ProdutoModel produtoRetorno = new ProdutoModel();
        ClienteModel clienteModel = new ClienteModel();
        AcaoFormVenda acaoFormVenda = new AcaoFormVenda();
        VendaModel vendaModel = new VendaModel();




        public frmVenda() => InitializeComponent();

        private void label3_Click(object sender, EventArgs e)
        {
            // Pode inserir lógica aqui futuramente se desejar.


        }

        // botão limpar formulário
        private void button1_Click(object sender, EventArgs e)
        {
            DesabilitaBotões();
            LimpaCamposProduto();

            // btRegistrar.Enabled = false;
        }
        BuscarProduto buscarProduto = new BuscarProduto();
        private void brBuscarProduto_Click(object sender, EventArgs e)
        {


            produtoRetorno = acaoFormVenda.BuscarNovoProdutoCodBarras(tbCodigoBarras.Text.Trim());
            if (produtoRetorno == null)
            {
                //produto não encontrado
                return;
            }


            if (produtoRetorno.Quantidade <= 0 && produtoRetorno.CodigoBarras != "01" && produtoRetorno.CodigoBarras != "02")
            {

                DialogResult resultado = MessageBox.Show("Produto sem estoque.\nGostaria de adicionar?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resultado == DialogResult.Yes)
                {
                    // Aqui você pode chamar o formulário de cadastro de produto ou realizar outra ação.

                    MessageBox.Show("Aqui aplicarei a adição do produto");

                }
                else
                {
                    LimpaCamposProduto();
                }

                return;
            }

            tbDescricao.Text = produtoRetorno.NomeProduto;
            tbPrecoUnitario.Text = produtoRetorno.Preco.ToString("C2");
            tbQuantidade.Text = "1";



            brBuscarProduto.Enabled = false;
            btAddCarrinho.Enabled = true;
            tbQuantidade.Enabled = true;
            tbCodigoBarras.Enabled = false;
        }

        // Estou criando uma propriedade para atualizar a tabela. Nela eu estou desabilitando duas colunas. 
        private void AtualizaTabela()
        {

            dgListaDeProdutos.DataSource = null;
            dgListaDeProdutos.DataSource = acaoFormVenda.AtualizarCarrinho();
            dgListaDeProdutos.Columns["Id_venda"].Visible = false;
            dgListaDeProdutos.Columns["IdProdutos"].Visible = false;
            AtualizarTotalDoGrid(dgListaDeProdutos, lbTotal, "PrecoTotal");
            dgListaDeProdutos.Columns["NomeProdutos"].HeaderText = "Produto";
            dgListaDeProdutos.Columns["CodigoBarras"].HeaderText = "Código de Barras";
            dgListaDeProdutos.Columns["PrecoUnitario"].HeaderText = "Preço Unitário";
            dgListaDeProdutos.Columns["Quantidade"].HeaderText = "Quantidade";
            dgListaDeProdutos.Columns["PrecoTotal"].HeaderText = "Preço Total";
            dgListaDeProdutos.Columns["Anotacao"].HeaderText = "Anotação";




            dgListaDeProdutos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void AtualizarTotalDoGrid(DataGridView grid, Label destino, string coluna)
        {
            decimal total = 0;

            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells[coluna].Value != null &&
                    decimal.TryParse(row.Cells[coluna].Value.ToString(), out decimal valor))
                {
                    total += valor;
                }
            }

            destino.Text = total.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
        }



        // Aqui eu vou preencher o grid com o produto selecionado.
        private void btAddCarrinho_Click(object sender, EventArgs e)
        {
            if (tbQuantidade.Text == "" || tbQuantidade.Text == "0")
            {
                MessageBox.Show("Por favor, informe a quantidade do produto.");
                return;
            }
            // Adicionando a quantidade que está no campo para o objeto retornado e chama a classe pra realizar o calculo
            bool NumeronoTbQuantidade = int.TryParse(tbQuantidade.Text.Trim(), out int quantidadeTbQuantidade);

            if (NumeronoTbQuantidade == false)
            {
                MessageBox.Show("Esse campo só aceita numeros");
                return;
            }

            int qtd = int.Parse(tbQuantidade.Text);

            if (produtoRetorno.Quantidade < qtd)
            {
                MessageBox.Show($"Quantidade insuficiente em estoque. Disponível: {produtoRetorno.Quantidade} unidade(s).");
                return;
            }


            acaoFormVenda.AddCarrinho(produtoRetorno, quantidadeTbQuantidade);

            // listaProdutoVendidoModel.Add(acaoFormVenda.AddCarrinho(produtoRetorno, quantidadeTbQuantidade));

            AtualizaTabela();
            LimpaCamposProduto();
            DesabilitaBotões();
            tbDescricao.Focus();
        }

        private void tbQuantidade_TextChanged(object sender, EventArgs e)
        {
            decimal precoUnitario;
            int quantidade;

            if (!decimal.TryParse(tbPrecoUnitario.Text.Replace("R$", "").Trim(), out precoUnitario))
            {
                // MessageBox.Show("Preço unitário inválido. Por favor, verifique o valor.");
                tbPrecoUnitario.Text = 0m.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
                tbValorTotalProduto.Clear();
                return;
            }

            if (!int.TryParse(tbQuantidade.Text.Trim(), out quantidade) || quantidade <= 0)
            {
                // MessageBox.Show("Quantidade inválida. Por favor, insira um número maior que zero.");
                tbQuantidade.Text = "1";
                tbValorTotalProduto.Clear();
                return;
            }



            // adicionando o preço do produto x a quantidade

            decimal total = precoUnitario * quantidade;
            tbValorTotalProduto.Text = total.ToString("C2");
        }

        private void dgListaDeProdutos_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            //Aqui eu crio o indice da tabela de acordo com que os produtos são adicionados.
            using (SolidBrush b = new SolidBrush(dgListaDeProdutos.RowHeadersDefaultCellStyle.ForeColor))
            {
                string linha = (e.RowIndex + 1).ToString();
                e.Graphics.DrawString(linha, dgListaDeProdutos.Font, b, e.RowBounds.Location.X + 10, e.RowBounds.Location.Y + 4);
            }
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


        private void frmVenda_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1245, 543);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            clienteModel.IdCliente = 2;
            CarregarFuncionarios();
            PreencherGridBuscaProdutoPorDescricao();
        }


        //Buscar cliente para a venda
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


        //Botão finalizar venda
        private void btRegistrar_Click(object sender, EventArgs e)
        {
             /* vendaModel = acaoFormVenda.RegistraVendaParcial(clienteModel);
              tbDesconto.Enabled = true;
              gbPagamento.Enabled = true;

              tbTotal.Text = vendaModel.Valor_venda.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
              tbDesconto.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", 0);
              CalculaDesconto();

              tbDesconto.Focus();
              GruposProdutos(false);
              cbQtdParcelas.SelectedIndex = 0;*/

            var itensVenda = new List<ItemVendaModel>();
            foreach (DataGridViewRow row in dgListaDeProdutos.Rows)
            {
                if (row.IsNewRow) continue;
                var item = new ItemVendaModel
                {
                    IdProdutos = (int)row.Cells["IdProdutos"].Value,
                    NomeProdutos = row.Cells["NomeProdutos"].Value.ToString(),
                    CodigoBarras = row.Cells["CodigoBarras"].Value.ToString(),
                    PrecoUnitario = (decimal)row.Cells["PrecoUnitario"].Value,
                    Quantidade = (int)row.Cells["Quantidade"].Value,
                    PrecoTotal = (decimal)row.Cells["PrecoTotal"].Value,
                    Anotacao = row.Cells["Anotacao"].Value?.ToString() ?? string.Empty
                };
                itensVenda.Add(item);
            }


            frmFechamentoVenda frm = new frmFechamentoVenda(itensVenda);
            frm.Show();



        }

        public void GruposProdutos(bool status)
        {

            gbProduto.Enabled = status;
            gbEstoque.Enabled = status;
            gbListaProdutos.Enabled = status;


        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btAlterarQuantidade_Click(object sender, EventArgs e)
        {

        }

        private void btAlterarPreco_Click(object sender, EventArgs e)
        {
            if (dgListaDeProdutos.SelectedRows.Count > 0)
            {
                ProdutoModel produtoRemovido = new ProdutoModel
                {
                    IdProdutos = (int)dgListaDeProdutos.SelectedRows[0].Cells["IdProdutos"].Value,
                    NomeProduto = dgListaDeProdutos.SelectedRows[0].Cells["NomeProdutos"].Value.ToString(),
                    CodigoBarras = dgListaDeProdutos.SelectedRows[0].Cells["CodigoBarras"].Value.ToString(),
                    Preco = (decimal)dgListaDeProdutos.SelectedRows[0].Cells["PrecoUnitario"].Value,
                    Quantidade = (int)dgListaDeProdutos.SelectedRows[0].Cells["Quantidade"].Value
                };

                acaoFormVenda.DeletarProdutoCarrinho(produtoRemovido);


            }
            AtualizaTabela();

        }


        /// <summary>
        /// Metodo para manipular os botões
        /// </summary>
        private void DesabilitaBotões()
        {
            brBuscarProduto.Enabled = true;
            btAddCarrinho.Enabled = false;
            //btRegistrar.Enabled = true;
            tbQuantidade.Enabled = false;
            tbCodigoBarras.Enabled = true;
        }

        /// <summary>
        /// Metodo para limpar campos produto
        /// </summary>

        private void LimpaCamposProduto()
        {
            tbCodigoBarras.Clear();
            tbDescricao.Clear();
            tbPrecoUnitario.Clear();
            tbQuantidade.Clear();
            tbValorTotalProduto.Clear();
        }

        private void tbTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CalculaDesconto();
            AtualizaParcela();

        }

        public void CalculaDesconto()
        {
            try
            {
                // Remove símbolos e formata corretamente os valores
                decimal total = NormalizacaoDinheiro.NormalizarValor(tbTotal.Text);
                //Convert.ToDecimal(tbTotal.Text.Replace("R$", "").Replace(".", "").Replace(",", ""));
                decimal desconto = NormalizacaoDinheiro.NormalizarValor(tbDesconto.Text);
                //Convert.ToDecimal(tbDesconto.Text.Replace("R$", "").Replace(".", "").Replace(",", ""));

                if (desconto > total)
                {
                    MessageBox.Show("O desconto não pode ser maior que o total da venda.");
                    tbDesconto.Text = "0,00";
                    return;
                }

                decimal totalComDesconto = (total - desconto);

                // Atualiza textbox com valor formatado como moeda
                tbTotalComDesconto.Text = totalComDesconto.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
                lbTotalDaVenda.Text = totalComDesconto.ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao calcular desconto: {ex.Message}");
            }
        }

        private void tbDescricao_TextChanged(object sender, EventArgs e)
        {
            var texto = tbDescricao.Text.Trim();
            if (texto.Count() > 0)
            {
                tbCodigoBarras.Enabled = false;
            }
            else
            {
                tbCodigoBarras.Enabled = true;
            }


            PreencherGridBuscaProdutoPorDescricao();
        }


        private void PreencherGridBuscaProdutoPorDescricao()
        {
            SelectBuscaProdutoPorDescricao selectBuscaProdutoPorDescricao = new SelectBuscaProdutoPorDescricao();
            var descricao = tbDescricao.Text;
            try
            {
                DataTable dt = selectBuscaProdutoPorDescricao.SelectBuscaProdutoDescricao(descricao);
                dgEstoque.DataSource = dt;
                dgEstoque.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgEstoque.Columns["id_produto"].Visible = false;
                dgEstoque.Columns["nome_produto"].HeaderText = "Produto";
                dgEstoque.Columns["codigo_barras"].HeaderText = "Código de Barras";
                dgEstoque.Columns["grupo"].HeaderText = "Grupo";
                dgEstoque.Columns["preco"].HeaderText = "Preço";
                dgEstoque.Columns["quantidade"].HeaderText = "Quantidade";
                dgEstoque.Columns["anotacao"].Visible = false;
            }
            catch
            {

                dgListaDeProdutos.DataSource = null;
            }
        }

        private void tbDesconto_TextChanged(object sender, EventArgs e){
           //  Remove R$, pontos e vírgulas
            string texto = tbDesconto.Text.Replace("R$", "").Replace(",", "").Replace(".", "").TrimStart('0');

            if (texto.Length == 0)
                texto = "0";

            decimal valor = Convert.ToDecimal(texto) / 100;
            tbDesconto.Text = string.Format(System.Globalization.CultureInfo.GetCultureInfo("pt-BR"), "{0:C2}", valor);
            tbDesconto.SelectionStart = tbDesconto.Text.Length;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void gbPagamento_Enter(object sender, EventArgs e)
        {

        }

        private void btFinalizar_Click(object sender, EventArgs e)
        {
            // Valida se os campos obrigatórios estão preenchidos antes de finalizar a venda
            if (tbTotalComDesconto.Text == "" || cbbFormaPagamento.Text == "" || cmbVendedor.Text == "")

            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            // Verifica se o cliente foi selecionado
            bool loginok = false;


            using (frmConfirmaUsuárioAcesso loginRetonro = new frmConfirmaUsuárioAcesso())
            {

                loginRetonro.Usuario = cmbVendedor.Text;
                loginRetonro.ShowDialog();
                loginok = loginRetonro.ValorRetornado;


                if (loginok == false)
                {
                    MessageBox.Show("Usuário não autorizado a finalizar venda!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

            }



            // Registra a venda
            int idvendedor = 0;

            // Verifica o vendedor selecionado e obtém o ID
            foreach (var funcionario in funcionarios)
            {
                if (funcionario.RetornaFuncionario().LoginFuncionario == cmbVendedor.Text)
                {
                    idvendedor = funcionario.RetornaFuncionario().IdFuncionario;
                }
            }


            var vendaModelFina = new VendaModel
            {

                Id_cliente_venda = clienteModel.IdCliente,
                Valor_venda = NormalizacaoDinheiro.NormalizarValor(tbTotal.Text),
                //Valor_venda = Convert.ToDecimal(tbTotal.Text.Replace("R$", "").Replace(".", "").Replace(",", "")) / 100,
                Data_venda = DateTime.Now,
                Valor_desconto = NormalizacaoDinheiro.NormalizarValor(tbDesconto.Text),
                //Convert.ToDecimal(tbDesconto.Text.Replace("R$", "").Replace(".", "").Replace(",", "")) / 100,
                Valor_final = NormalizacaoDinheiro.NormalizarValor(tbTotalComDesconto.Text),
                //Convert.ToDecimal(tbTotalComDesconto.Text.Replace("R$", "").Replace(".", "").Replace(",", "")) / 100,
                FormaPag_venda = cbbFormaPagamento.Text,
                Id_vendedor_venda = idvendedor,
                Obs_venda = rtbObs.Text,
            };

            // Salva caderneta


            var valor = Convert.ToDecimal(tbTotalComDesconto.Text.Replace("R$", "").Replace(".", "").Replace(",", "")) / 100;



            if (cbbFormaPagamento.Text == "Caderneta")
            {
                if (tbCPFCNPJ.Text == "11111111111")
                {
                    MessageBox.Show("Não é possivel marcar para o cliente Balcão!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                CadernetaCliente caderneta = new CadernetaCliente(
                   clienteModel.IdCliente,
                    tbNomeCliente.Text,
                    tbCPFCNPJ.Text,
                    valor,
                    "marcou",
                    DateTime.Now,
                    rtbObs.Text,
                    cmbVendedor.Text
                );

                SalvarPagamentoCaderneta salvarPagamentoCaderneta = new SalvarPagamentoCaderneta();
                salvarPagamentoCaderneta.SalvarPagamentoSaldoDevedor(caderneta);
            }
            bool retorno = acaoFormVenda.RegistrarNovaVenda(vendaModelFina);


            MessageBox.Show("Venda registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (retorno)
            {
                this.Close();
            }

        }

        private void lbTotal_Click(object sender, EventArgs e)
        {

        }

        private void dgEstoque_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string codigoBarras = dgEstoque.Rows[e.RowIndex].Cells["codigo_barras"].Value.ToString();
            string descricao = dgEstoque.Rows[e.RowIndex].Cells["nome_produto"].Value.ToString();

            tbCodigoBarras.Text = codigoBarras;
            tbDescricao.Text = descricao;


        }

        private void dgListaDeProdutos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgListaDeProdutos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void StatusBotaoRegistrar()
        {
            bool temDados = dgListaDeProdutos.Rows
        .Cast<DataGridViewRow>()
        .Any(row => !row.IsNewRow && row.Cells.Cast<DataGridViewCell>().Any(cell => cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString())));

            btRegistrar.Enabled = temDados;



        }

        private void dgListaDeProdutos_ControlAdded(object sender, ControlEventArgs e)
        {
            StatusBotaoRegistrar();
        }

        private void dgListaDeProdutos_ControlRemoved(object sender, ControlEventArgs e)
        {
            StatusBotaoRegistrar();
        }

        private void dgListaDeProdutos_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            StatusBotaoRegistrar();
        }

        private void dgListaDeProdutos_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            StatusBotaoRegistrar();
        }

        private void tbTotalComDesconto_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
 


        }

        private void cbbFormaPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
           

            if (cbbFormaPagamento.Text == "Credito")
            {
                tbParcela.Enabled = true;
                cbQtdParcelas.Enabled = true;
            }
            else
            {
                tbParcela.Enabled = false;
                cbQtdParcelas.Enabled = false;
            }

        }

        private void lbDinheiroEntrada_Click(object sender, EventArgs e)
        {

        }

        private void btAddItens_Click(object sender, EventArgs e)
        {
            GruposProdutos(true);
            gbPagamento.Enabled = false;
            LimpaCamposProduto();
            DesabilitaBotões();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbQtdParcelas_SelectedIndexChanged(object sender, EventArgs e)
        {

            AtualizaParcela();
        }

        public void AtualizaParcela()
        {
            decimal valortotal = NormalizacaoDinheiro.NormalizarValor(tbTotalComDesconto.Text);
            //decimal valortotal = Convert.ToDecimal(tbTotalComDesconto.Text.Replace("R$", "").Replace(".", "").Replace(",", "")) / 100;
            int quantidade = cbQtdParcelas.SelectedIndex + 1;
            tbParcela.Text = (valortotal / quantidade).ToString("C2", new System.Globalization.CultureInfo("pt-BR"));
        }

    }
}