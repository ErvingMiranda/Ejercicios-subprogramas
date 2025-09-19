using System;
/* 8.	Diseñe un procedimiento que al ingresar un numero permita identificar si el número es primo o no es primo 
(sabiendo que los números primos solo son divisibles por la unidad y el valor del número).*/
class Program
{
    static void Main()
    {
        Console.WriteLine(new string('=', 27) + "\nDetector de números primos.\n" + new string('=', 27));
        int numero = LeerNumeroValido();

        if (EsPrimo(numero))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{numero} es un número primo.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{numero} no es un número primo.");
            Console.ResetColor();
        }
    }

    // Procedimiento para leer y validar la entrada
    static int LeerNumeroValido()
    {
        int numero;
        while (true)
        {
            Console.Write("Ingrese un número entero: ");
            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out numero) || numero <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Entrada no válida. Por favor, ingrese un número entero mayor que 0.");
                Console.ResetColor();
                continue;
            }
            return numero;
        }
    }

    // Procedimiento para determinar si un número es primo
    static bool EsPrimo(int numero)
    {
        if (numero <= 3)
            return numero > 1;

        if (numero % 2 == 0 || numero % 3 == 0)
            return false;

        for (int i = 5; i * i <= numero; i += 6)
        {
            if (numero % i == 0 || numero % (i + 2) == 0)
                return false;
        }
        return true;
    }
}