/*
Ejercicio 2: Intercambiar valores (uso de ref)
}
y = temp;
static void Intercambiar(ref int x, ref int y)
*/

using System;

class Program
{
    // Subprograma para intercambiar valores usando ref
    static void Intercambiar(ref int x, ref int y) //1
    {
        int temp = x; //2
        x = y; //3
        y = temp;//4
    }

    // Método para leer y validar un double desde consola
    static int Leer(string mensaje)
    {
        int valor;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Entrada inválida. Por favor, ingresa un número válido: ");
            Console.ResetColor();
        }
        return valor;
    }

    static void Main()
    {
        Console.WriteLine(new string('=', 42) + "\nIntercambio de valores entre dos variables.\n" + new string('=', 42));

        int a = Leer("Introduce el primer valor (a): ");
        int b = Leer("Introduce el segundo valor (b): ");
        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine($"Antes del intercambio: a = {a}, b = {b}");
        Console.ResetColor();

        Intercambiar(ref a, ref b);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Después del intercambio: a = {a}, b = {b}");
        Console.ResetColor();
    }
}