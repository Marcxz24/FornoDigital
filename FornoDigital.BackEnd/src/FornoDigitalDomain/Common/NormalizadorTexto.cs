using System.Globalization;
using System.Text;

namespace FornoDigitalDomain.Common
{
    /// <summary>
    /// Normaliza textos usados como chave de agrupamento ou de busca exata,
    /// para que variações de acento, espaços e maiúsculas representem o mesmo valor.
    /// </summary>
    public static class NormalizadorTexto
    {
        /// <summary>
        /// Remove acentos, reduz espaços repetidos e converte para maiúsculas.
        /// Exemplo: " São  josé " vira "SAO JOSE".
        /// </summary>
        public static string NormalizarChave(string texto)
        {
            ArgumentNullException.ThrowIfNull(texto);

            var decomposto = texto.Trim().Normalize(NormalizationForm.FormD);
            var resultado = new StringBuilder(decomposto.Length);
            var ultimoFoiEspaco = false;

            foreach (var caractere in decomposto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caractere) == UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                if (char.IsWhiteSpace(caractere))
                {
                    if (!ultimoFoiEspaco)
                    {
                        resultado.Append(' ');
                    }

                    ultimoFoiEspaco = true;
                    continue;
                }

                ultimoFoiEspaco = false;
                resultado.Append(caractere);
            }

            return resultado
                .ToString()
                .Normalize(NormalizationForm.FormC)
                .ToUpperInvariant();
        }
    }
}
