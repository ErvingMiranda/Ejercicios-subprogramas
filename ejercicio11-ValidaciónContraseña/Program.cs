/*
11.	Desarrolla una función en C# que reciba como parámetro una cadena de texto representando una contraseña, y devuelva un valor booleano (true o false) dependiendo de si la contraseña cumple con los siguientes requisitos de seguridad:
-	Tiene al menos 8 caracteres.
-	Contiene al menos una letra mayúscula.
-	Contiene al menos un número.
La función debe realizar las validaciones una por una y retornar true solo si se cumplen las tres condiciones. En caso contrario, debe devolver false.
*/
using System;
using System.Linq;

class Programa
{
    static void Main(string[] args)
    {
        bool reiniciar = true;

        while (reiniciar)
        {
            Console.Clear();
            Console.WriteLine("Ingrese una contraseña para validar:");
            string contraseña = Console.ReadLine();

            ValidarContraseña(contraseña);

            while (true)
            {
                Console.WriteLine("\n¿Desea validar otra contraseña? (s/n):");
                string opcion = Console.ReadLine().ToLower();

                if (opcion == "s")
                {
                    reiniciar = true;
                    break;
                }
                else if (opcion == "n")
                {
                    reiniciar = false;
                    break;
                }
                else
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                }
            }
        }

        static void ValidarContraseña(string contraseña)
        {
            bool longitudCorrecta = contraseña.Length >= 8;
            bool tieneMayuscula = contraseña.Any(char.IsUpper);
            bool tieneNumero = contraseña.Any(char.IsDigit);

            Console.WriteLine("\nResultados de validación:");

            // Longitud
            if (longitudCorrecta)
                MostrarEnVerde("✓ Contiene al menos 8 caracteres");
            else
                MostrarEnRojo("✗ No tiene 8 caracteres");

            // Mayúsculas
            if (tieneMayuscula)
                MostrarEnVerde("✓ Contiene al menos una mayúscula");
            else
                MostrarEnRojo("✗ No tiene mayúsculas");

            // Números
            if (tieneNumero)
                MostrarEnVerde("✓ Contiene al menos un número");
            else
                MostrarEnRojo("✗ No contiene números");

            // Resultado final
            if (longitudCorrecta && tieneMayuscula && tieneNumero)
                MostrarEnVerde("\nLa contraseña es válida");
            else
                MostrarEnRojo("\nLa contraseña NO es válida");
        }

        static void MostrarEnVerde(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }

        static void MostrarEnRojo(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(mensaje);
            Console.ResetColor();
        }
    }
}
