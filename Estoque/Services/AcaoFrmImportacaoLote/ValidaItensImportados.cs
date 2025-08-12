using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmImportacaoLote
{
    internal class ValidaItensImportados
    {

        public List<ProdutoModel> validaItensDaLista(List<ProdutoModel> listaProdutosInput)
        {
            List<int> listaDeLinhasErro = new List<int>();
            List<ProdutoModel> listaProdutos = new List<ProdutoModel>(listaProdutosInput);

            int quantidadeLinha = listaProdutos.Count();

            if (quantidadeLinha == 0)
            {
                MessageBox.Show("Nenhum produto foi importado, verifique o arquivo e tente novamente.");
                return null;
            }
            int cont = 0;
            bool erro = false;
            foreach (var produto in listaProdutos)
            {
                erro = false;
                if (produto.NomeProduto == null || produto.NomeProduto.Trim() == "")
                {
                    erro = true; continue;
                }
                if (produto.CodigoBarras == null)
                {
                    erro = true; continue;
                }
                if (produto.Grupo == null || produto.Grupo.Trim() == "")
                {
                    erro = true; continue;
                }
                if (produto.Preco <= 0)
                {
                    erro = true; continue;
                }
                if (produto.Quantidade < 0)
                {
                    erro = true; continue;
                }

                if (erro == true)
                {
                    listaProdutos.RemoveAt(cont) ;    
                }
                cont++;
            }

            return listaProdutos;
        }
    }
}
