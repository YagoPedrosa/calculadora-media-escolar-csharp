using System.Globalization;

namespace ex001
{
    class Program
    {
        static void Main(string[] args)
        {
            const int totalNotas = 4;
            double[] notas = new double[totalNotas];
            double media = 0.0;

            Console.WriteLine("Calculadora de media escolar");
            Console.WriteLine();

            for (int i = 0; i < totalNotas; i++)
            {
                notas[i] = LerNota(i + 1);
            }

            Console.WriteLine();
            Console.WriteLine("Notas informadas:");

            for (int i = 0; i < totalNotas; i++)
            {
                Console.WriteLine($"{i + 1}a nota: {notas[i]:F1}");
                media += notas[i];
            }

            media /= totalNotas;

            Console.WriteLine();
            Console.WriteLine($"A media do aluno e: {media:F1}");
        }

        static double LerNota(int numeroNota)
        {
            while (true)
            {
                Console.Write($"Digite a {numeroNota}a nota: ");
                string? entrada = Console.ReadLine();

                bool notaValida = double.TryParse(
                    entrada?.Replace(',', '.'),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out double nota
                );

                if (notaValida && nota >= 0 && nota <= 10)
                {
                    return nota;
                }

                Console.WriteLine("Informe uma nota valida entre 0 e 10.");
            }
        }
    }
}
