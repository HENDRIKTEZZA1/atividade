using System;

class Program
{
    static void Main()
    {
        string[] vetor = { "Ana", "10", "Bruno", "20", "Carlos", "30", "Daniel", "40", "Eduardo", "50" };

        Console.Write("Digite o valor a ser pesquisado: ");
        string busca = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < vetor.Length; i++)
        {
            if (vetor[i] == busca)
            {
                Console.WriteLine($"Encontrado na posição {i}");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("não encontrado");
        }
    }
}