using Estoque.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Estoque.Services;
using Estoque.Services.AcaoFrmClientes;
using Estoque.Entities;
using Estoque.Entities.Services;

namespace Estoque.Formularios
{
    public partial class frmCadastroCliente : Form
    {
        public frmCadastroCliente()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frmCadastroCliente_Load(object sender, EventArgs e)
        {
            tbRua.Enabled = false;
            tbBairro.Enabled = false;
            tbCidade.Enabled = false;
            tbEstado.Enabled = false;
            tbPais.Enabled = false;
        }

        private void gbdadosCliente_Enter(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tbnSalvar_Click(object sender, EventArgs e)
        {


            // instanciando o obj e salvando os valores. 
            //No caso, tenho dois campos, um de CPF outro de CNPJ, então se um estiver preenchido, o outro deve ser ignorado.

            string documento ="";
            ClienteModel cliente = new ClienteModel();

            if (new string(mtbCPF.Text.Where(char.IsDigit).ToArray()) != "")
            {
                documento = new string(mtbCPF.Text.Where(char.IsDigit).ToArray());
            }

            if (new string(mtbCNPJ.Text.Where(char.IsDigit).ToArray()) != "")
            {
                documento = new string(mtbCNPJ.Text.Where(char.IsDigit).ToArray());
            }

            cliente.Cliente_Nome = tbNome.Text;
            cliente.Cliente_CPF = documento;
            cliente.Cliente_Telefone = new string(mtbTelefone.Text.Where(char.IsDigit).ToArray());
            cliente.Cliente_Celular = new string(mtbCelular.Text.Where(char.IsDigit).ToArray());
            cliente.Cliente_Rua = tbRua.Text;
            cliente.Cliente_Numero = tbNumero.Text;
            cliente.Cliente_CEP = new string(mtbCEP.Text.Where(char.IsDigit).ToArray());
            cliente.Cliente_Bairro = tbBairro.Text;
            cliente.Cliente_Cidade = tbCidade.Text;
            cliente.Cliente_Estado = tbEstado.Text;
            cliente.Cliente_Pais = tbPais.Text;
            cliente.Cliente_Email = tbEmail.Text;


            BotaoSalvarClientes salvarCliente = new BotaoSalvarClientes();
            bool retornoSalvarCliente = salvarCliente.SalvarCliente(cliente);

            if (retornoSalvarCliente) this.Close();
        }

        private void mtbCNPJ_Click(object sender, EventArgs e)
        {
            mtbCPF.Text = string.Empty;
        }

        private void mtbCPF_Click(object sender, EventArgs e)
        {
            mtbCNPJ.Text = string.Empty;
        }

        private async void mtbCEP_Leave(object sender, EventArgs e)
        {
            RetornaCEPServices retornaCEPServices = new RetornaCEPServices();

            RetornaCEPEntitie retornaCEPEntitie =  await retornaCEPServices.RetornaCEPAsync(mtbCEP.Text);
            bool retorno = true;

            if (retornaCEPEntitie != null)
            {
                tbRua.Text = retornaCEPEntitie.Logradouro;
                tbBairro.Text = retornaCEPEntitie.Bairro;
                tbCidade.Text = retornaCEPEntitie.Localidade;
                tbEstado.Text = retornaCEPEntitie.Uf;
                tbPais.Text = "Brasil";
                
            }
            else
            {
                tbRua.Enabled = retorno;
                tbBairro.Enabled = retorno;
                tbCidade.Enabled = retorno;
                tbEstado.Enabled = retorno;
                tbPais.Enabled = retorno;
            }
        }

        private void mtbCPF_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void mtbCNPJ_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
