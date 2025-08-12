using Estoque.Model;
using Estoque.Services;
using Estoque.Services.AcaoFrmCadastro;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Estoque.Formularios
{
    public partial class frmCadastro : Form
    {
        public void EstadoInicial()
        {
            ckBoxAddCodigo.Checked = false;
            tbId.Enabled = false;
            tbName.Enabled = false;
            tbCodigoBarras.Enabled = false;
            CbGrupo.Enabled = false;
            tbPreco.Enabled = false;
            tbQuantidade.Enabled = false;
            rtbAnotacao.Enabled = false;
            btnCancelar.Enabled = false;
            btnSalvar.Enabled = false;
            btnNovo.Enabled = true;
            tbIdGrupoProduto.Enabled = false;
            tbGrupoProduto.Enabled = false;
            btnSalvarGrupo.Enabled = false;
            btnCancelarGrupoProduto.Enabled = false;
        }

        public void Limpacampos()
        {
            tbId.Text = string.Empty;
            tbName.Text = string.Empty;
            tbCodigoBarras.Text = string.Empty;
            CbGrupo.SelectedIndex = -1;
            tbPreco.Text = string.Empty;
            tbQuantidade.Text = string.Empty;
            rtbAnotacao.Text = string.Empty;
        }
        public void BuscarGrupoProduto()
        {
            try
            {
                CbGrupo.Items.Clear();

                var buscarProduto = new BuscaGrupoProdutos();
                List<string> reader = new List<string>(buscarProduto.BuscarGrupo());
                foreach (string grupo in reader)
                {
                    CbGrupo.Items.Add(grupo);
                }

                if (CbGrupo.Items.Count > 0)
                    CbGrupo.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar grupos de produtos: " + ex.Message);
            }
        }


        public frmCadastro()
        {
            InitializeComponent();
            EstadoInicial();
        }

        private void frmCadastro_Load(object sender, EventArgs e)
        {
            EstadoInicial();
            AtualizaGrid();
            this.Size = new Size(816, 489); // Tamanho fixo do form pro usuário não cagar a tela
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// trava o redimencionamento
            this.MaximizeBox = false; // e não deixa maximizar
            

        }

        public void AtualizaGrid()
        {
            try
            {
                var buscaGrids = new BuscaGrids();

                dtGridProduto.DataSource = buscaGrids.PreencherGrid();
                dtGridGrupoProduto.DataSource = buscaGrids.PreencherGridGrupoProduto();


            }
            catch (Exception)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados");

            }
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        public void dtGridProduto_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPageGrupoProduto_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            // tbId.Enabled = true;
            tbName.Enabled = true;
            tbCodigoBarras.Enabled = true;
            CbGrupo.Enabled = true;
            tbPreco.Enabled = true;
            tbQuantidade.Enabled = true;
            rtbAnotacao.Enabled = true;
            btnCancelar.Enabled = true;
            btnNovo.Enabled = false;
            btnSalvar.Enabled = true;
            BuscarGrupoProduto();
            CbGrupo.SelectedIndex = -1;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpacampos();
            EstadoInicial();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {


            //Estou instanciando o objeto PRODUTO
            var produto = new ProdutoModel();
            try
            {
                produto.NomeProduto = tbName.Text;
                produto.Grupo = CbGrupo.Text;
                produto.Preco = Convert.ToDecimal(tbPreco.Text.Replace("R$", "").Replace(",", "").Trim())/100;
                produto.Quantidade = int.Parse(tbQuantidade.Text);
                produto.Anotacao = rtbAnotacao.Text;

                //validar se o check box de código está ativo
                if (ckBoxAddCodigo.Checked)
                {
                    var gerarCodigoDeBarras = new GerarCodigoDeBarras();

                    produto.CodigoBarras = gerarCodigoDeBarras.GeraCodigo();
                }
                else
                {
                    produto.CodigoBarras = tbCodigoBarras.Text;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Os campos Nome, Preço e Quantidade são obrigatórios.\nSe não houver produto a quantidade deve ser 0.");
                return;
            }

            //Estou abstraindo do botão multiplos códigos. Nesse caso estou passando para a classe botão salvar dete form o objeto produto.
            BotaoSalvarFrmCadastro botaoSalvar = new BotaoSalvarFrmCadastro(produto);

            //valida se o código de barras já existe.
            if (!botaoSalvar.ValidaCodBarras(produto.CodigoBarras)) return;


            //Salvar o produto

            if (!botaoSalvar.SalvarProduto()) return;

            else
            {
                Limpacampos();
                EstadoInicial();
            }
        }

        private void tbQuantidade_TextChanged(object sender, EventArgs e)
        {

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

        private void ckBoxAddCodigo_CheckedChanged(object sender, EventArgs e)
        {

            if (ckBoxAddCodigo.Checked)
            {
                tbCodigoBarras.Enabled = false;
            }
            else
            {
                tbCodigoBarras.Enabled = true;
            }

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            tbGrupoProduto.Enabled = true;
            btnNovoGrupo.Enabled = false;
            btnSalvarGrupo.Enabled = true;
            btnCancelarGrupoProduto.Enabled = true;

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            var grupoProduto = new GrupoProdutoModel();
            if (tbGrupoProduto.Text == "")
            {
                MessageBox.Show("O campo GRUPO é obrigatório");
                return;
            }

            grupoProduto.NomeGrupoProduto = tbGrupoProduto.Text;

            //instanciei o objeto
            BotaoSalvarFrmCadastroGrupo salvarGrupo = new BotaoSalvarFrmCadastroGrupo(grupoProduto);


            if (!salvarGrupo.SalvarGrupoProduto()) return;

            InicioGrupoProduto();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            InicioGrupoProduto();
        }

        private void InicioGrupoProduto()
        {
            tbGrupoProduto.Enabled = false;
            btnNovoGrupo.Enabled = true;
            btnSalvarGrupo.Enabled = false;
            btnCancelarGrupoProduto.Enabled = false;
            tbGrupoProduto.Text = string.Empty;
        }

        private void button1_Click_3(object sender, EventArgs e)
        {
            AtualizaGrid();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            AtualizaGrid();
        }

        private void frmCadastro_FormClosed(object sender, FormClosedEventArgs e)
        {
            //frmHome home = new frmHome();
            //home.Show();
        }

        private void CbGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
