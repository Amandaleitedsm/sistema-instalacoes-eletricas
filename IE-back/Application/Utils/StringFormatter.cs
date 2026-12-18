namespace Application.Utils
{
    public static class TextExtensions
    {
        public static string FormatarTitulo(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            var palavras = input.ToLower().Split(' ');
            var resultado = new List<string>();

            var abreviacoes = new HashSet<string> { "pvc", "dr", "idr", "led", "tp", "tc", "mm" };

            foreach (var palavra in palavras)
            {
                if (string.IsNullOrEmpty(palavra)) continue;

                if (abreviacoes.Contains(palavra))
                {
                    resultado.Add(palavra.ToUpper());
                }
                else if (palavra == "mm" || palavra == "m" || palavra == "cm" || palavra == "v" || palavra == "a" || palavra == "km")
                {
                    resultado.Add(palavra);
                }
                else
                {
                    var palavraFormatada = char.ToUpper(palavra[0]) + palavra.Substring(1);
                    resultado.Add(palavraFormatada);
                }
            }

            return string.Join(" ", resultado);
        }
    }
}
