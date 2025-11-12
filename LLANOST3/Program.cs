using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ARREGLO ALEATORIO Y BÚSQUEDA ===\n");

        // Pedir tamaño del arreglo
        Console.Write("Ingrese la longitud del arreglo: ");
        int n = int.Parse(Console.ReadLine());

        int[] arreglo = new int[n];
        Random random = new Random();

        // 1️⃣ Generar elementos aleatorios (0 a 20)
        for (int i = 0; i < n; i++)
        {
            arreglo[i] = random.Next(0, 21);
        }

        // 2️⃣ Mostrar los elementos del arreglo
        Console.WriteLine("\nElementos del arreglo:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"[{arreglo[i]}] ");
        }
        Console.WriteLine();

        // 3️⃣ Buscar un elemento en el arreglo
        Console.Write("\nIngrese el valor que desea buscar: ");
        int valorBuscado = int.Parse(Console.ReadLine());

        List<int> posiciones = new List<int>();

        for (int i = 0; i < n; i++)
        {
            if (arreglo[i] == valorBuscado)
                posiciones.Add(i);
        }

        // Mostrar resultados
        if (posiciones.Count > 0)
        {
            Console.WriteLine($"\nEl valor {valorBuscado} se encontró en las siguientes posiciones:");
            foreach (int pos in posiciones)
            {
                Console.WriteLine($"Índice {pos}");
            }
        }
        else
        {
            Console.WriteLine($"\nEl valor {valorBuscado} no se encuentra en el arreglo.");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
