using System;

class Program
{
    static void Main()
    {
        double suma = 0;
        int cantidad = 0;
        string entrada;

        Console.WriteLine("Ingrese las notas del estudiante (1 a 10).");
        Console.WriteLine("Escriba 'fin' para terminar.");

        while (true)
        {
            Console.Write("Nota: ");
            entrada = Console.ReadLine();

            if (entrada.ToLower() == "fin")
            {
                break;
            }

            if (double.TryParse(entrada, out double nota))
            {
                if (nota >= 1 && nota <= 10)
                {
                    suma += nota;
                    cantidad++;
                }
                else
                {
                    Console.WriteLine("La nota debe estar entre 1 y 10.");
                }
            }
            else
            {
                Console.WriteLine("Entrada inválida. Ingrese un número o 'fin'.");
            }
        }

        if (cantidad > 0)
        {
            double promedio = suma / cantidad;
            Console.WriteLine("El promedio del estudiante es: " + promedio);
        }
        else
        {
            Console.WriteLine("No se ingresaron notas.");
        }

        Console.ReadKey();
    }
}