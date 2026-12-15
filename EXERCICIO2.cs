using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n1 - Converter Celsius para Fahrenheit");
            Console.WriteLine("2 - Tabuada");
            Console.WriteLine("3 - Maior de dois números");
            Console.WriteLine("0 - Sair");

            Console.Write("Opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    double celsius, fahrenheit;

                    Console.Write("Temperatura em Celsius: ");
                    celsius = double.Parse(Console.ReadLine());

                    fahrenheit = celsius * 1.8 + 32;

                    Console.WriteLine($"F = {fahrenheit:F1}");
                    break;

                case 2:
                    int numero;

                    Console.Write("Digite um número: ");
                    numero = int.Parse(Console.ReadLine());

                    for (int i = 1; i <= 10; i++)
                    {
                        Console.WriteLine($"{numero} x {i} = {numero * i}");
                    }
                    break;

                case 3:
                    double a, b;

                    Console.Write("Primeiro número: ");
                    a = double.Parse(Console.ReadLine());

                    Console.Write("Segundo número: ");
                    b = double.Parse(Console.ReadLine());

                    if (a > b)
                    {
                        Console.WriteLine($"O maior é {a}");
                    }
                    else if (b > a)
                    {
                        Console.WriteLine($"O maior é {b}");
                    }
                    else
                    {
                        Console.WriteLine("Os dois são iguais");
                    }
                    break;

                case 0:
                    Console.WriteLine("Até logo!");
                    break;

                default:
                    Console.WriteLine("Opção inválida");
                    break;
            }

        } while (opcao != 0);
    }
}