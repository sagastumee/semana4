using System;

class Program
{
    static void Main()
    {
        int numero;

        Console.Write("Ingrese un número entero positivo: ");
        numero = Convert.ToInt32(Console.ReadLine());

        for (int i = 1; i <= numero; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }

        Console.ReadKey();
    }
}