using Estoque.Model;
using Estoque.Services.AcaoFrmVendas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Formularios
{
    public partial class frmEntradaProdutoManual : Form
    {
        public frmEntradaProdutoManual()
        {
            InitializeComponent();
            BuscaEstoque("",'d');
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            var texto = tbDescricao.Text.Trim();
            if (texto.Count() > 0)
            {
                tbCodBarras.Enabled = false;
                tbCodBarras.Clear();
            }
            else
            {
                tbCodBarras.Enabled = true;
            }
            BuscaEstoque(tbDescricao.Text, 'd');
            

        }

        public void BuscaEstoque(string item,char tipo)
        {
            SelectBuscaProdutoPorDescricao selectBuscaProdutoPorDescricao = new SelectBuscaProdutoPorDescricao();
            DataTable dt = null;

            if (tipo == 'd')
            {
                try
                {
                    dt = selectBuscaProdutoPorDescricao.SelectBuscaProdutoDescricao(item);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }
            else if (tipo == 'c')
            {
                try
                {
                   
                    dt = selectBuscaProdutoPorDescricao.SelectBuscaProdutoCod(item);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }          

            
            try
            {
                
                dgEstoque.DataSource = dt;
                dgEstoque.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgEstoque.Columns["id_produto"].HeaderText = "ID Produto";
                dgEstoque.Columns["nome_produto"].HeaderText = "Produto";
                dgEstoque.Columns["codigo_barras"].HeaderText = "Código de Barras";
                dgEstoque.Columns["grupo"].HeaderText = "Grupo";
                dgEstoque.Columns["preco"].HeaderText = "Preço";
                dgEstoque.Columns["quantidade"].HeaderText = "Quantidade";
                dgEstoque.Columns["anotacao"].Visible = false;
            }
            catch
            {

                dgEstoque.DataSource = null;
            }
        }

        private void tbCodBarras_TextChanged(object sender, EventArgs e)
        {

            var texto = tbCodBarras.Text.Trim();
            if (texto.Count() > 0)
            {
                tbDescricao.Enabled = false;
                tbDescricao.Clear();
            }
            else
            {
                tbDescricao.Enabled = true;
            }
            BuscaEstoque(tbCodBarras.Text, 'c');

        }

        private void dgEstoque_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            



        }

        private void btConfirmar_Click(object sender, EventArgs e)
        {
           
            if (tbQuantidade.Text.Trim().Count() == 0)
            {
                MessageBox.Show("EDP 001 - Informe a quantidade do produto", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbQuantidade.Focus();
                return;
            }

            try
            {
                AlteracaoQuantidadeModel alteracaoQuantidadeModel = new AlteracaoQuantidadeModel();
                alteracaoQuantidadeModel.Id = idProduto;
                alteracaoQuantidadeModel.Quantidade = Convert.ToInt32(tbQuantidade.Text.Trim());


               bool retornoSelect =  alteracaoQuantidadeModel.AdicionaProduto();

                if (retornoSelect)
                {
                    MessageBox.Show("Quantidade alterada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show("EDP 002 - Erro ao adicionar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            FormaOrigial();
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            FormaOrigial();

        }

        private void FormaOrigial()
        {
            tbQuantidade.Enabled = false;
            btConfirmar.Enabled = false;
            tbCodBarras.Enabled = true;
            tbDescricao.Enabled = true;
            btCancelar.Enabled = false;
            dgEstoque.Enabled = true;

            tbCodBarras.Clear();
            tbDescricao.Clear();
            tbQuantidade.Clear();
            dgEstoque.Select();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            OpcaoDeEntrada();

        }


        private void OpcaoDeEntrada()
        {
            if (tbOpcao.Value == 0)
            {
                FormaOrigial();
                gbCadastroManual.Enabled = true;
                gbEntradaAutomatica.Enabled = false;
            }
            else if (tbOpcao.Value == 1)
            {
                gbCadastroManual.Enabled = false;
                gbEntradaAutomatica.Enabled = true;

            }
        }

        private void frmEntradaProdutoManual_Load(object sender, EventArgs e)
        {
            
        }

        private void dgEstoque_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (tbOpcao.Value == 0)
            {

                string codigoBarras = dgEstoque.Rows[e.RowIndex].Cells["codigo_barras"].Value.ToString();
                idProduto = Convert.ToInt32(dgEstoque.Rows[e.RowIndex].Cells["id_produto"].Value);

                tbCodBarras.Text = codigoBarras;
                tbQuantidade.Enabled = true;
                btConfirmar.Enabled = true;
                tbCodBarras.Enabled = false;
                tbDescricao.Enabled = false;
                dgEstoque.Enabled = false;
                btCancelar.Enabled = true;
                tbQuantidade.Focus();

            }
            else if (tbOpcao.Value == 1)
            {
                return;
            }
        }
        int idProduto;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            var retornoProduto = new ProdutoModel();

          
            try
           { 
               
                BuscarProduto buscarProduto = new BuscarProduto();
                retornoProduto = buscarProduto.BuscarProdutoCodigoBarras(tbCodAutomatico.Text);
               // MessageBox.Show("Produto encontrado: " + retornoProduto.NomeProduto, "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
            catch (Exception ex)
            {
                return;
            }



            try
            {
                AlteracaoQuantidadeModel alteracaoQuantidadeModel = new AlteracaoQuantidadeModel();
                alteracaoQuantidadeModel.Id = retornoProduto.IdProdutos;
                alteracaoQuantidadeModel.Quantidade = 1;


                bool retornoSelect = alteracaoQuantidadeModel.AdicionaProduto();

                for (int i = 0; i <= 100; i++)
                {
                    tbCodAutomatico.Enabled = false;
                    pbLoad.Value = i;
                    Thread.Sleep(1);
                }
                tbCodAutomatico.Enabled = true;
                tbCodAutomatico.Clear();
                pbLoad.Value = 0;
                BuscaEstoque("", 'd');
            }
            catch (Exception ex)
            {
              //  MessageBox.Show("EDP 002 - Erro ao adicionar produto: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }




            tbCodAutomatico.Focus();



        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
