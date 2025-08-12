using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.IO;
using Estoque.Model;

namespace Estoque.Services.AcaoFrmImportacaoLote
{
    internal class ImportaArquivo
    {
        public string BuscaCaminho()
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Title = "Selecione um arquivo";
                ofd.Filter = "Documentos (*.csv)|*.csv";

                // Deixa o usuário escolher o arquivo onde quiser.
                ofd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string caminhoArquivo = ofd.FileName;
                    return caminhoArquivo;
                }

                else return null; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir o arquivo: " + ex.Message);
                return null;

            }
        }


        public List<ProdutoModel> AbreArquivo(string camminho)
        {
            //Crio uma lista, abro o arquivo, pego linha a linha e vou salvando em um vetor
            //Ao salvar o vetor da linha, salvo ele na Lista criada e devolvo a lista.
            List<ProdutoModel> ListaProduto = new List<ProdutoModel>();

           string[] linhas = File.ReadAllLines(camminho);

            for (int i = 0; i < linhas.Length; i++) 
            {
                string[] campos = linhas[i].Split(',');
                try
                {
                    ProdutoModel produto = new ProdutoModel
                    {

                        NomeProduto = campos[0],
                        CodigoBarras = campos[1],
                        Grupo = campos[2],
                        Preco = Convert.ToDecimal(campos[3], CultureInfo.InvariantCulture),
                        Quantidade = Convert.ToInt32(campos[4]),
                        Anotacao = campos[5]
                    };
                    ListaProduto.Add(produto);
                }
                catch
                {
                    continue; 
                }
            }
            return ListaProduto;
        }





    }
}
