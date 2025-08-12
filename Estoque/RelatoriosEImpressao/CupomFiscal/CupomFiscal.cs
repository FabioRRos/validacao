using Estoque.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Estoque.RelatoriosEImpressao.CupomFiscal
{
    internal class CupomFiscal
    {
       // public List<ItemVendaModel> itensVenda = new List<ItemVendaModel>();
        private List<ListaProdutoVendidoModel> itensVenda = new List<ListaProdutoVendidoModel>();
        public VendaModel vendaModelTemp = new VendaModel();

        public CupomFiscal()
        {

        }


        public CupomFiscal(List<ListaProdutoVendidoModel> itensVenda, VendaModel vendaModelTemp)
        {
            this.itensVenda = itensVenda;
            this.vendaModelTemp = vendaModelTemp;
        }

        public void ImprimirCupomFiscal()
        {
            var cabecalhoCupom = new CabecalhoCupom();
            string texto = cabecalhoCupom.CriaCabecalhoDoCupom();

            ItensVendaCupom itensVendaCupom = new ItensVendaCupom();
            string corpoCupom = itensVendaCupom.CriaListaDeVendas(itensVenda);

            FechamentoCupom fechamentoCupom = new FechamentoCupom(vendaModelTemp);
            string resumoVenda = fechamentoCupom.FechamentoVenda();

            // Divide as partes em arrays de linhas
            string[] linhasCabecalho = texto.Split('\n');
            string[] linhasCorpo = corpoCupom.Split('\n');
            string[] linhasResumo = resumoVenda.Split('\n');

            

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                Font fonteNormal = new Font("Courier New", 8);
                Font fonteResumo = new Font("Courier New", 8);

                float y = 0;
                float margemEsquerda = 10;
                float alturaLinhaNormal = fonteNormal.GetHeight(e.Graphics);
                float alturaLinhaResumo = fonteResumo.GetHeight(e.Graphics);

                // Imprime cabeçalho
                foreach (string linha in linhasCabecalho)
                {
                    e.Graphics.DrawString(linha, fonteNormal, Brushes.Black, margemEsquerda, y);
                    y += alturaLinhaNormal;
                }

                // Imprime corpo (itens vendidos)
                foreach (string linha in linhasCorpo)
                {
                    e.Graphics.DrawString(linha, fonteNormal, Brushes.Black, margemEsquerda, y);
                    y += alturaLinhaNormal;
                }

                // Imprime resumo com fonte maior e negrito
                foreach (string linha in linhasResumo)
                {
                    e.Graphics.DrawString(linha, fonteResumo, Brushes.Black, margemEsquerda, y);
                    y += alturaLinhaResumo;
                }
            };

            try
            {
                pd.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao imprimir: " + ex.Message);
            }
        }


    }
}
