using System;

class Program
{
    static void Main()
    {
        double peso, altura, imc;

        Console.Write("Peso (kg): ");
        peso = double.Parse(Console.ReadLine());

        Console.Write("Altura (m): ");
        altura = double.Parse(Console.ReadLine());

        imc = peso / (altura * altura);

        if (imc < 18.5)
        {
            Console.WriteLine($"IMC {imc:F1} - Abaixo do peso");
        }
        else if (imc < 25)
        {
            Console.WriteLine($"IMC {imc:F1} - Peso normal");
        }
        else if (imc < 30)
        {
            Console.WriteLine($"IMC {imc:F1} - Sobrepeso");
        }
        else
        {
            Console.WriteLine($"IMC {imc:F1} - Obesidade");
        }
    }
}