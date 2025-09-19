using System;
using System.Linq;
/* 9.	Crea una función que identifique la edad ingresada, si ingresa un valor negativo o cero muestre un mensaje de ERROR, seguido distinguir la edad ingresada, 
si es menor de 18, indicar que es menor de edad, si ingresa mayor a 18 y menor a 60, indicar que es una persona mayor de edad, y por último si es mayor de 60, 
indicar que es una persona adulto mayor.*/
class Program
{
    public static void Main()
    {
        Console.WriteLine(new string('=', 21) + "\nRegistro de usuarios.\n" + new string('=', 21));

        string nombre = LeerNombre();
        int edad = LeerEdad();

        string estado = ClasificarEdad(edad);

        if (estado == "ERROR")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ERROR: La edad ingresada no es válida.");
            Console.ResetColor();
        }
        else
        {
            Console.WriteLine($"Nombre: {nombre}\nEdad: {edad} años\nEstado: {estado}");
        }
    }

    static string LeerNombre()
    {
        string nombre;
        do
        {
            Console.Write("Ingrese su nombre: ");
            nombre = Console.ReadLine();

            // Validación: solo texto, no números ni caracteres especiales
            if (string.IsNullOrWhiteSpace(nombre) ||
                !nombre.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: El nombre solo debe contener letras y espacios.");
                Console.ResetColor();
                nombre = null;
            }
        } while (string.IsNullOrWhiteSpace(nombre));
        return nombre;
    }

    static int LeerEdad()
    {
        int edad;
        while (true)
        {
            Console.Write("Ingrese su edad: ");
            string entrada = Console.ReadLine();
            if (int.TryParse(entrada, out edad) && edad > 0 && edad < 100)
            {
                return edad;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ERROR: Ingrese un valor numérico válido entre 1 y 99.");
            Console.ResetColor();
        }
    }

    static string ClasificarEdad(int edad)
    {
        if (edad <= 0)
            return "ERROR";
        if (edad < 18)
            return "Menor de edad";
        if (edad < 60)
            return "Mayor de edad";
        return "Adulto mayor";
    }
}