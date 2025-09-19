/*
Ejercicio 3: Validar si un número es par
}
return numero % 2 == 0;
static bool EsPar
{
(int numero)
*/
using System;

class Program
{
    static void Main()
    {
        bool continuar = true;
        while (continuar)
        {
            Console.WriteLine(new string('=', 40) + "\nVerificación de números pares e impares.\n" + new string('=', 40));
            int numero = Leer("-->Introduce un número: ");
            
            if (EsPar(numero))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("El número es par."); //el 0 tambien es considerado par puesto que al ser dividido entre 2 da como resultado 0 de residuo.
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("El número es impar.");
                Console.ResetColor();
            }

            Console.Write("\n¿Deseas reiniciar el programa?\n (s) o pulse cualquier tecla para salir: ");
            string respuesta = Console.ReadLine().Trim().ToLower();
            continuar = (respuesta == "s");
            Console.Clear();
        }
    }

    static bool EsPar(int numero) //1 y 2
    {
        return numero % 2 == 0; //3
    }
    static int Leer(string mensaje)
    {
        int numero;
        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Entrada inválida. Por favor, ingresa un número válido: ");
            Console.ResetColor();
            Console.Write("\n--> Introduce un número:");
        }

        return numero;
    }
}