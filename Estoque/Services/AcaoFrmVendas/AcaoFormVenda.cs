using Estoque.Model;
using Estoque.Services.AcaoFrmVendas;
using Estoque.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Security.Cryptography.X509Certificates;
using MySqlX.XDevAPI;
using Estoque.Formularios;
using Estoque.RelatoriosEImpressao.CupomFiscal;
using Estoque.Model.CRUD_Pagamento;

namespace Estoque.Services.AcaoFrmVendas
{

    internal class AcaoFormVenda
    {
        private List<ListaProdutoVendidoModel> carrinho = new List<ListaProdutoVendidoModel>();
        RegistrarVendas registrarVendas = new RegistrarVendas();
        int idVenda = 0;
        public VendaModel vendaModelTemp = new VendaModel();


        public ProdutoModel BuscarNovoProdutoCodBarras(string codigoBarras)
        {
            ProdutoModel produtoRetorno = new ProdutoModel();


            //Chamando a classe que busca o produto
            var buscarProduto = new BuscarProduto();
            // capinha
            if (codigoBarras == "01")
            {
                string descricao;
                double preco;

                using (frmPelicula pelicula = new frmPelicula())
                {
                    if (pelicula.ShowDialog() == DialogResult.OK)
                    {
                        (descricao, preco) = pelicula.ValorRetornado;
                        produtoRetorno.NomeProduto = descricao;
                        produtoRetorno.Preco = Convert.ToDecimal(preco);
                        produtoRetorno.CodigoBarras = codigoBarras;

                    }

                    else
                        return null;

                }
            }
            // pelicula 
            else if (codigoBarras == "02")
            {
                string descricao;
                double preco;

                using (frmCapinhas capinhas = new frmCapinhas())
                {
                    if (capinhas.ShowDialog() == DialogResult.OK)
                    {
                        (descricao, preco) = capinhas.ValorRetornado;

                        produtoRetorno.NomeProduto = descricao;
                        produtoRetorno.Preco = Convert.ToDecimal(preco);
                        produtoRetorno.CodigoBarras = codigoBarras;
                    }
                    else                   
                        return null;

                }

            }

            else
            {
                try
                {
                    //Busco o produto pelo código de barras e salvo no obj instanciado la no começo.
                    produtoRetorno = buscarProduto.BuscarProdutoCodigoBarras(codigoBarras);
                    if (produtoRetorno == null)
                    {
                        MessageBox.Show("ACFM001 - Produto não encontrado.");
                        return null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ACFM002 - Erro ao buscar produto: {ex.Message}");
                    return null;
                }
            }
            return produtoRetorno;
        }


        public List<ListaProdutoVendidoModel> AddCarrinho(ProdutoModel produtoModel, int quantidade)
        {

            decimal valorFinalProduto = produtoModel.Preco * quantidade;

            try
            {
                var item = new ListaProdutoVendidoModel
                {
                    IdProdutos = produtoModel.IdProdutos,
                    Id_venda = 0, // depois eu troco o valor aqui >>  RegistrarItensNovaVendas();
                    NomeProdutos = produtoModel.NomeProduto,
                    CodigoBarras = produtoModel.CodigoBarras,
                    PrecoUnitario = produtoModel.Preco,
                    Quantidade = quantidade,
                    PrecoTotal = valorFinalProduto,
                    Anotacao = produtoModel.Anotacao
                };
                carrinho.Add(item);

                return carrinho;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ACFM003 - Erro ao adicionar produto ao carrinho: {ex.Message}");
                return null;
            }

        }


        public List<ListaProdutoVendidoModel> DeletarProdutoCarrinho(ProdutoModel produto)
        {
            if (!carrinho.Any())
            {
                MessageBox.Show("Carrinho está vazio.");
                return carrinho;
            }

            try
            {
                int removidos = carrinho.RemoveAll(c =>
                    c.IdProdutos == produto.IdProdutos &&
                    c.NomeProdutos == produto.NomeProduto &&
                    c.CodigoBarras == produto.CodigoBarras &&
                    c.PrecoUnitario == produto.Preco &&
                    c.Quantidade == produto.Quantidade
                );

                if (removidos > 0)
                {
                    MessageBox.Show($"{removidos} produto(s) removido(s) do carrinho.");
                }
                else
                {
                    MessageBox.Show("Produto não encontrado no carrinho.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ACFM004 - Ocorreu um erro ao remover o produto: {ex.Message}");
            }

            return carrinho;
        }



        public List<ListaProdutoVendidoModel> AtualizarCarrinho()
        {
            return carrinho;
        }


        public bool RegistrarNovaVenda(VendaModel vendaModel)
        {            

            try
            {
                idVenda = registrarVendas.RegistrarNovaVendas(vendaModel);
                var pagamentoModel = new PagamentoModel();
                pagamentoModel.IdVenda = idVenda;
                pagamentoModel.TipoPagamento = vendaModel.FormaPag_venda;
                pagamentoModel.ValorPago = vendaModel.Valor_venda;
                pagamentoModel.Parcelas = 1; // Definindo como 1, pois é uma venda à vista
                pagamentoModel.ValorParcela = vendaModel.Valor_venda; // Valor total da venda
                pagamentoModel.DataPagamento = DateTime.Now; // Data atual do pagamento
                C_Pagamento c_Pagamento = new C_Pagamento();
                c_Pagamento.InserirPagamento(pagamentoModel); // Registrando o pagamento

            }
            catch (Exception ex)
            {
                MessageBox.Show($"ACFM004 - Erro ao registrar venda: {ex.Message}");

            }

    
          bool retorno =   RegistrarItensNovaVendas(idVenda);


            var cupomFiscal = new CupomFiscal(carrinho, vendaModel);
            cupomFiscal.ImprimirCupomFiscal();


           
            

            return retorno;

        }
       

        public bool RegistrarItensNovaVendas(int id)
        {
            List<ItemVendaModel> itensParaRegistrar = new List<ItemVendaModel>();


            foreach (var item in carrinho)
            {
                var itemVenda = new ItemVendaModel
                {
                    IdProdutos = item.IdProdutos,
                    Id_venda = id, // Usando o ID da venda registrada
                    NomeProdutos = item.NomeProdutos,
                    CodigoBarras = item.CodigoBarras,
                    PrecoUnitario = item.PrecoUnitario,
                    Quantidade = item.Quantidade,
                    PrecoTotal = item.PrecoTotal,
                    Anotacao = item.Anotacao
                };
                itensParaRegistrar.Add(itemVenda);

                //Aqui dou baixa no estoque

                if (item.CodigoBarras == "01" || item.CodigoBarras == "02")
                {
                    // Se o produto for uma película ou capinha, não altera o estoque
                    continue;

                }
                else
                {
                    // Se for um produto normal, altera a quantidade no estoque
                    AlteracaoQuantidadeModel alteracaoQuantidadeModel = new AlteracaoQuantidadeModel
                    {
                        Id = item.IdProdutos,
                        Quantidade = item.Quantidade
                    };
                    alteracaoQuantidadeModel.RemoveProduto();
                }                   
            }

            bool retorno = registrarVendas.RegistrarItensNovaVendas(itensParaRegistrar);


            return retorno;
        }

       
        public VendaModel RegistraVendaParcial(ClienteModel cliente)
        {
            vendaModelTemp.Id_cliente_venda = @cliente.IdCliente;
            vendaModelTemp.Valor_venda = carrinho.Sum(x => x.PrecoTotal); // soma o total de todos os produtos. Função lambda que emula o foreach
            vendaModelTemp.Data_venda = DateTime.Now.Date;
            vendaModelTemp.FormaPag_venda = "";
            vendaModelTemp.Id_vendedor_venda = 0; 

            return vendaModelTemp;
        }


    }
}
    