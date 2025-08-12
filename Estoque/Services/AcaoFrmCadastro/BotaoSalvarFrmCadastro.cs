using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmCadastro
{
    internal class BotaoSalvarFrmCadastro
    {
        private ProdutoModel _produto;

        public BotaoSalvarFrmCadastro(ProdutoModel produto)
        {
            Produto = produto;
        }

        public ProdutoModel Produto
        {
            get => _produto;
            set
            {
                if (string.IsNullOrWhiteSpace(value.NomeProduto) ||
                    value.Preco == 0 ||
                    value.Quantidade == 0)
                {
                    MessageBox.Show("Os campos Nome, Preço e Quantidade são obrigatórios.\nSe não houver produto a quantidade deve ser 0.");
                    return ;
                }

                _produto = value;
            }
        }


        public bool ValidaCodBarras(string codigo_barras)
        {
            var selectModel = new SelectModel();
            bool retornoConsulta = selectModel.SelectColunaWhere(_produto.CodigoBarras);

            if (!retornoConsulta)
            {
                MessageBox.Show("O código de barras já está atribuido a outro produto.");
                return retornoConsulta;
            }

            return retornoConsulta;
        }


        public bool SalvarProduto()
        {
            var cadastrarProduto = new CadastrarProduto();
            bool retorno = cadastrarProduto.CadastroProduto(Produto);
            if (retorno)
            {
                MessageBox.Show("Produto cadastrado com sucesso!");
                return true;
            }
            else
            {
                MessageBox.Show("Erro ao cadastrar o produto.");
                return false;
            }






        }  }
}
