using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.Services.AcaoFrmImportacaoLote
{
    internal class SalvarLote
    {
        public bool salvarLoteImputado (List<ProdutoModel> listaImportada)
        {
            foreach (var produto in listaImportada)
            {
                SelectModel selectModel = new SelectModel();

                if (selectModel.SelectColunaWhere(produto.CodigoBarras))
                    {
                    try
                    {
                        CadastrarProduto cadastrarProduto = new CadastrarProduto();
                        cadastrarProduto.CadastroProduto(produto);
                    }
                    catch
                    {
                        MessageBox.Show($"SALTEP001 - Não foi possivel cadastrar o {produto.NomeProduto}");
                        return false;
                    }

                }

                else
                {
                    MessageBox.Show($"O código de barras {produto.CodigoBarras} já está cadastrado.\n Não conseguimos cadastrar o produto {produto.NomeProduto}.");
                    continue;
                }


                

            }
            return true;
        }

    }
}
