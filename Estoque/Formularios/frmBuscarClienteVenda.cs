using Estoque.Model;
using Estoque.Services.AcaoFrmCaderneta;
using System;
using System.Drawing;
using System.Windows.Forms;
namespace Estoque.Formularios
{
    public partial class frmBuscarClienteVenda : Form
    {
         public frmBuscarClienteVenda()
        {
            InitializeComponent();
        }
        private void frmBuscarClienteVenda_Load(object sender, EventArgs e)
        {
            this.Size = new Size(400, 400); // Tamanho fixo do form pro usuário não cagar a tela
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// trava o redimencionamento
            this.MaximizeBox = false; // e não deixa maximizar
            try
            {
                var buscaGrids = new PreencheGridClientesCaderneta();
                dgClientesCadeneta.DataSource = buscaGrids.GridCliente();

                dgClientesCadeneta.Columns["IdCliente"].HeaderText = "Id";
                dgClientesCadeneta.Columns["cliente_Nome"].HeaderText = "Nome";
                dgClientesCadeneta.Columns["cliente_CPF"].HeaderText = "CPF";
            }
            catch (Exception)
            {
                MessageBox.Show("COCLI0003 - Erro ao conectar ao banco de dados");
            }
        }
        private void dgClientesCadeneta_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        ClienteModel cliente = new ClienteModel();
        private void dgClientesCadeneta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var linha = dgClientesCadeneta.Rows[e.RowIndex];

                string valorid = linha.Cells["IdCliente"].Value.ToString();
                string valorNome = linha.Cells["cliente_Nome"].Value.ToString();
                string valorCPF = linha.Cells["cliente_CPF"].Value.ToString();
                //ClienteModel cliente = new ClienteModel();
                cliente.IdCliente = int.Parse(valorid);
                cliente.Cliente_Nome = valorNome;
                cliente.Cliente_CPF = valorCPF;

                RetornoSelecionado = new ClienteModel()
                {
                    IdCliente = cliente.IdCliente,
                    Cliente_Nome = cliente.Cliente_Nome,
                    Cliente_CPF = cliente.Cliente_CPF
                };

                // AVISO: Fecha o form e avisa que retorno foi gerado
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        public ClienteModel RetornoSelecionado { get; set; }

        private void button1_Click(object sender, EventArgs e)
        {

            string campoCPF = tbCPFBUSCAR.Text;

            if (campoCPF == "")
            {
                MessageBox.Show("Campo obrigatório em branco");
                return;
            }

            foreach (DataGridViewRow row in dgClientesCadeneta.Rows)
            {
                if (row.Cells["cliente_CPF"].Value.ToString().Equals(campoCPF))
                {
                    dgClientesCadeneta.ClearSelection();
                    row.Selected = true;
                    dgClientesCadeneta.CurrentCell = row.Cells[0];
                    dgClientesCadeneta.FirstDisplayedScrollingRowIndex = row.Index;
                    return;
                }
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btCadastrar_Click(object sender, EventArgs e)
        {

        }

        private void dgClientesCadeneta_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
