using Estoque.Model;
using Estoque.Services.AcaoFrmFuncionario;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Formularios
{
    public partial class frmFuncionario : Form
    {
        
        public frmFuncionario()
        {
            InitializeComponent();
        }

        public void formTamanhoInicial()
        {
            this.Size = new Size(230, 230); // Tamanho fixo do form pro usuário não cagar a tela
                                            //Campos inicio
            tbLogin.Enabled = true;
            tbSenha.Enabled = true;
            tbLogin.Text = string.Empty;
            tbSenha.Text = string.Empty;
            tbNovaSenha1.Text = string.Empty;
            tbNovaSenha2.Text = string.Empty;
        }

        private void frmFuncionario_Load(object sender, EventArgs e)
        {
            formTamanhoInicial();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;// trava o redimencionamento
            this.MaximizeBox = false; // e não deixa maximizar



        }

        private void frmFuncionario_FormClosing(object sender, FormClosingEventArgs e)
        {
            frmHome home = new frmHome();
            home.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnConfirmarSenha_Click(object sender, EventArgs e)
        {
            
            //Aqui colocar a regra de buscar a senha
            bool retornoLogin;
            bool retornoSenha;

            AlteraSenhaFuncionario validaLogin = new AlteraSenhaFuncionario();

            //A validação de campo vazio
            if (tbLogin.Text =="" || tbSenha.Text == "")
            {
                MessageBox.Show("Por favor, preencha todos os campos antes de continuar.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            

            //A lógica deste select é, True = Não localizado. False = Localizado.
            retornoLogin = validaLogin.ValidaLoginESenha(tbLogin.Text, tbSenha.Text);

            if (retornoLogin)
            {
                this.Size = new Size(230, 380);
                tbLogin.Enabled = false;
                tbSenha.Enabled = false;

            }
            else
            {
                MessageBox.Show("Usuário ou senha incorreto.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
               

            }

        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            bool retornoAtualizaSenha = true;
            if (tbNovaSenha1.Text == "" || tbNovaSenha2.Text == "")
            {
                MessageBox.Show("Por favor, preencha todos os campos antes de continuar.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            if (tbNovaSenha1.Text == tbNovaSenha2.Text)
            {
                string novaSenha = tbNovaSenha1.Text;
                //Aqui eu vou fazer o insert
                FuncionarioModel funcionario = new FuncionarioModel(tbLogin.Text, tbSenha.Text);
                AlteraSenhaFuncionario alterarsenha = new AlteraSenhaFuncionario(funcionario, novaSenha);

                retornoAtualizaSenha = alterarsenha.GetPassword();

                //Aqui é a consequencia do meu insert

                if (retornoAtualizaSenha)
                {
                formTamanhoInicial();
                tbLogin.Enabled = true;
                tbSenha.Enabled = true;
                    this.Close();
                }


            }
            else
            {
                MessageBox.Show("As senhas informadas não coincidem. Por favor, verifique os campos e tente novamente.",
                "Atenção",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            }

        }

        private void tbSenha_TextChanged(object sender, EventArgs e)
        {
            tbSenha.UseSystemPasswordChar = true;


        }

        private void tbNovaSenha1_TextChanged(object sender, EventArgs e)
        {
            tbNovaSenha1.UseSystemPasswordChar = true;
        }

        private void tbNovaSenha2_TextChanged(object sender, EventArgs e)
        {
            tbNovaSenha2.UseSystemPasswordChar = true;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
    tbNovaSenha1.UseSystemPasswordChar = false;
    tbNovaSenha2.UseSystemPasswordChar = false;

            await Task.Delay(500); 

            tbNovaSenha1.UseSystemPasswordChar = true;
    tbNovaSenha2.UseSystemPasswordChar = true;



        }
    }
}
