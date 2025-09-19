/*
Ejercicio 1: Calcular el área de un triángulo
}
(double baseT, double altura)
return (baseT * altura) / 2;
static double CalcularAreaTriangulo
{
*/

using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine(new string('=', 35) + "\nCalculadora del área de triangulos.\n" + new string('=', 35));

            double baseT = ObtenerNumeroValido("Ingrese la base del triangulo: ");
            double altura = ObtenerNumeroValido("Ingrese la altura del triangulo: ");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"El area del triangulo es: {CalcularAreaTriangulo(baseT, altura):F2}"); //forma decimal con 2 digitos
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error inesperado: {ex.Message}");
        }

        Console.WriteLine("Presiona Enter para salir...");
        Console.ReadLine();
    }

    static double CalcularAreaTriangulo(double baseT, double altura) // 1 y 2
    {
        if (baseT <= 0 || altura <= 0)
            throw new ArgumentException("La base y la altura deben ser valores positivos");
        return (baseT * altura) / 2; //3
    }

    static double ObtenerNumeroValido(string mensaje) //se guarda como string para luego validar al convertir
    {
        double numero;
        while (true)
        {
            Console.Write(mensaje);
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: No puede estar vacío. Intente nuevamente.");
                Console.ResetColor();
                continue;
            }

            if (double.TryParse(input, out numero))
            {
                if (numero > 0)
                    return numero;
                else
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: El número debe ser mayor que cero. Intente nuevamente.");
                    Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Por favor ingrese un número válido. Intente nuevamente.");
                Console.ResetColor();
            }
        }
    }
}