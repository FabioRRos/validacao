using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Estoque.Model;
using Estoque.Services;
using Estoque.Services.AcaoFrmImportacaoLote;



namespace Estoque.Formularios
{
    public partial class frmImportacaoLote : Form
    {
        public frmImportacaoLote()
        {
            InitializeComponent();
        }
        

        private void btBuscar_Click(object sender, EventArgs e)
        {
            //Crio a lista que vou receber o arquivo
            List <ProdutoModel> listaProdutos = new List<ProdutoModel>();
            List<ProdutoModel> listaProdutosRetorno = new List<ProdutoModel>();

            ImportaArquivo importaArquivo = new ImportaArquivo();


           string diretorio = importaArquivo.BuscaCaminho();

            if (diretorio == null)
            {
                return;
            }
            listaProdutos = importaArquivo.AbreArquivo(diretorio);

            // Se tiver confuso, aqui eu mando a lista e recebo as linhas qucorrigidas
            ValidaItensImportados validaItensImportados = new ValidaItensImportados();
            listaProdutosRetorno = validaItensImportados.validaItensDaLista(listaProdutos);
            try
            {
                DtGridCadastrosLote.AutoGenerateColumns = true;
                DtGridCadastrosLote.DataSource = listaProdutosRetorno;

                listaProdutosGlobal = new List<ProdutoModel>(listaProdutosRetorno);

                btSalvar.Enabled = true;
                btBuscar.Enabled = false;
                DtGridCadastrosLote.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                DtGridCadastrosLote.Columns["IdProdutos"].Visible = false;
                DtGridCadastrosLote.Columns["NomeProduto"].HeaderText = "Produto";
                DtGridCadastrosLote.Columns["CodigoBarras"].HeaderText = "Código de Barras";
                DtGridCadastrosLote.Columns["Grupo"].HeaderText = "Grupo de produto";
                DtGridCadastrosLote.Columns["Preco"].HeaderText = "Preço";
                DtGridCadastrosLote.Columns["Preco"].DefaultCellStyle.Format = "C2"; // Formata o preço como moeda
                DtGridCadastrosLote.Columns["Quantidade"].HeaderText = "Quantidade";
                DtGridCadastrosLote.Columns["Anotacao"].HeaderText = "Anotação";




                MessageBox.Show($"Importação realizada com sucesso!\n{listaProdutosRetorno.Count} produtos importados.");
            }
            catch
            {
                MessageBox.Show("FIMP001 - Tente novamente");
                return;
            }



        }

            List<ProdutoModel> listaProdutosGlobal { get; set; }
 

        private void frmImportacaoLote_Load(object sender, EventArgs e)
        {
            btSalvar.Enabled = false;

        }

        private void DtGridCadastrosLote_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void DtGridCadastrosLote_AutoSizeColumnModeChanged(object sender, DataGridViewAutoSizeColumnModeEventArgs e)
        {
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            List<ProdutoModel> newlista = new List<ProdutoModel>(listaProdutosGlobal);

            SalvarLote salvarLote = new SalvarLote();
            bool retorno = salvarLote.salvarLoteImputado(newlista);
            
            if (!retorno)
            {
                MessageBox.Show("Erro ao salvar os produtos. Verifique os dados e tente novamente.");
                return;
            }

            MessageBox.Show("Processo de importação concluido.");

        }
    }
}
