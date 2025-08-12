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
    public partial class frmConfirmaUsuárioAcesso : Form
    {
        public bool ValorRetornado { get; set; }
        public string Usuario { get; set; }

        public frmConfirmaUsuárioAcesso()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool retornConsulta = false;

            if (tbsenha.Text == "")
            {
                MessageBox.Show("Senha não informada");
                return;
            }

            var selectModel = new Model.SelectModel();

            // Verifica se o usuário e senha estão corretos
           retornConsulta =  selectModel.SelectColunaWhere(tblogin.Text, "FuncionarioLogin");

            if (retornConsulta == false)
            {
                retornConsulta =  selectModel.SelectColunaWhere(tbsenha.Text, "FuncionarioSenha");
                if (retornConsulta == false)
                {
                    ValorRetornado = true;
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Usuário ou senha incorreta!");
                }
            }


           
           

        }

        private void frmConfirmaUsuárioAcesso_Load(object sender, EventArgs e)
        {
            tblogin.Text = Usuario;
        }

        private void tbsenha_TextChanged(object sender, EventArgs e)
        {
            tbsenha.PasswordChar = '*';
        }
    }
}
