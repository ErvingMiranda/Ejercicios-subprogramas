//5.	Determinar el mayor de tres números. Leer datos hasta que se digite le número -99.

using System;
class Program
{
    static void Main()
    {
        Console.WriteLine(new string('=', 25) + "\nComparador de 3 números.\n" + new string('=', 25));

        while (true)
        {
           
            double num1 = LeerNumero("\nIngrese el primer número (-99 para salir): ");
            if (num1 == -99) break;

            double num2 = LeerNumero("Ingrese el segundo número: ");
            double num3 = LeerNumero("Ingrese el tercer número: ");

            if (SonIguales(num1, num2, num3))
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Los tres números son iguales.");
                Console.ResetColor();
            }
            else
            {
                double mayor = ObtenerMayor(num1, num2, num3);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"El mayor de los tres números es: {mayor}");
                Console.ResetColor();
            }
        }

        Console.WriteLine("\nSaliendo...");
    }

    static double LeerNumero(string mensaje)
    {
        double numero;
        while (true)
        {
            Console.Write(mensaje);
            string? entrada = Console.ReadLine();
            if (double.TryParse(entrada, out numero))
            {
                return numero;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Entrada inválida. Por favor, ingrese un número válido.");
            Console.ResetColor();
        }
    }

    static bool SonIguales(double num1, double num2, double num3)
    {
        return num1 == num2 && num2 == num3;
    }

    static double ObtenerMayor(double num1, double num2, double num3)
    {
        double mayor = num1;
        if (num2 > mayor) mayor = num2;
        if (num3 > mayor) mayor = num3;
        return mayor;
    }
}