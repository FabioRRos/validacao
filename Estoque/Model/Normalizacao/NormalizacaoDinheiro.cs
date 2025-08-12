using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estoque.Model.Normalizacao
{
    internal static class NormalizacaoDinheiro
    {
        public static decimal NormalizarValor(string valorTexto)
        {
            // Remove tudo que não é dígito, vírgula ou ponto
            string valorLimpo = new string(valorTexto.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray());

            // Padroniza ponto para vírgula
            valorLimpo = valorLimpo.Replace('.', ',');

            // Se não tiver vírgula, assume que é centavos
            if (!valorLimpo.Contains(','))
            {
                if (valorLimpo.Length == 1)
                {
                    valorLimpo = "0,0" + valorLimpo; // "1" → "0,01"
                }
                else if (valorLimpo.Length == 2)
                {
                    valorLimpo = "0," + valorLimpo; // "12" → "0,12"
                }
                else
                {
                    // Se tiver mais de 2 dígitos, separa os dois últimos como centavos
                    string parteInteira = valorLimpo.Substring(0, valorLimpo.Length - 2);
                    string parteDecimal = valorLimpo.Substring(valorLimpo.Length - 2);
                    valorLimpo = $"{parteInteira},{parteDecimal}"; // "1234" → "12,34"
                }
            }
            else
            {
                // Já tem vírgula, então só garante que tenha duas casas decimais
                string[] partes = valorLimpo.Split(',');
                string parteInteira = partes[0];
                string parteDecimal = partes.Length > 1 ? partes[1] : "";

                if (parteDecimal.Length == 0)
                    parteDecimal = "00";
                else if (parteDecimal.Length == 1)
                    parteDecimal += "0";
                else if (parteDecimal.Length > 2)
                    parteDecimal = parteDecimal.Substring(0, 2);

                valorLimpo = $"{parteInteira},{parteDecimal}";
            }

            // Tenta converter
            if (decimal.TryParse(valorLimpo, out decimal valorNormalizado))
                return valorNormalizado;

            return 0m;
        }
    }
}
