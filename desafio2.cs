using System;

class Program
{
    static void Main()
    {
        int numero;
        bool esPrimo = true;

        Console.Write("Ingrese un número entero positivo: ");
        numero = Convert.ToInt32(Console.ReadLine());

        for (int i = 2; i < numero; i++)
        {
            if (numero % i == 0)
            {
                esPrimo = false;
                break;
            }
        }

        if (esPrimo && numero > 1)
        {
            Console.WriteLine("El número es primo");
        }
        else
        {
            Console.WriteLine("El número no es primo");
        }

        Console.ReadKey();
    }
}