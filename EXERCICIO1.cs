using System;

class Program
{
    static void Main()
    {
        int n;
        double nota, soma = 0, media;

        Console.Write("Quantas notas? ");
        n = int.Parse(Console.ReadLine());

        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Nota {i}: ");
            nota = double.Parse(Console.ReadLine());

            soma = soma + nota;
        }

        media = soma / n;

        Console.WriteLine($"Média {media:F1}");

        if (media >= 7)
        {
            Console.WriteLine("Aprovado");
        }
        else
        {
            Console.WriteLine("Reprovado");
        }
    }
}