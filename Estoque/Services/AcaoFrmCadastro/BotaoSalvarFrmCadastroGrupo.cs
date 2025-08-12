using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmCadastro
{
    internal class BotaoSalvarFrmCadastroGrupo
    {
        
        public BotaoSalvarFrmCadastroGrupo(GrupoProdutoModel grupoProduto)
        {
            GrupoProduto = grupoProduto;
        }

        public GrupoProdutoModel GrupoProduto { get; set;}



        public bool SalvarGrupoProduto()
        {
            var cadastrarGrupoProduto = new CadastrarGrupoProduto();
            bool retorno = cadastrarGrupoProduto.CadastrarGrupoProdutoNovo(GrupoProduto);
            if (retorno)
            {
                MessageBox.Show("Grupo do produto cadastrado com sucesso!");
                return true;
            }
            else
            {
                MessageBox.Show("Erro ao cadastrar o grupo do produto.");
                return false;
            }
        }
    }
}
