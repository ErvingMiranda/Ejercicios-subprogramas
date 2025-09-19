using System;
using System.Text.RegularExpressions;
/* 7.	Desarrolla una función en C# que reciba una palabra como parámetro y determine si dicha palabra es un palíndromo.
Una palabra es palíndromo cuando se lee igual de izquierda a derecha que de derecha a izquierda, sin importar si las letras están en mayúsculas o minúsculas.
*/
class Program
{
    static void Main()
    {
        Console.WriteLine(new string('=', 24) + "\nDetector de palíndromos.\n" + new string('=', 24));
        string palabra;
        do
        {
            Console.Write("Introduce una palabra: ");
            palabra = Console.ReadLine();

            if (!EsSoloCaracteres(palabra))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error. Solo se permiten caracteres, intenta otra vez.");
                Console.ResetColor();
                Console.Write("Introduce una palabra: ");
            }
        }
        while (!EsSoloCaracteres(palabra));

        if (EsPalindromo(palabra)) 
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("La palabra es un palíndromo.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("La palabra no es un palíndromo.");
            Console.ResetColor();
        }
    }   

    static bool EsSoloCaracteres(string texto)
    {
        return !string.IsNullOrEmpty(texto) && Regex.IsMatch(texto, @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ]+$");
    }

    static bool EsPalindromo(string palabra) //palabra que se lee igual de izquierda a derecha y al revez
    {
        if (string.IsNullOrEmpty(palabra))
            return false;

        string palabraNormalizada = palabra.ToLower();
        int izquierda = 0; //se establecen dos indices, uno al inicio y otro al final
        int derecha = palabraNormalizada.Length - 1;

        while (izquierda < derecha)
        {
            if (palabraNormalizada[izquierda] != palabraNormalizada[derecha]) //se comparan los caracteres en las posiciones de los indices
                return false; //si son difrerentes se devuelve un false
            izquierda++; //si son iguales, ambos se mueven un espacio hacia el centro
            derecha--; 
        }
        return true; 
    }
}