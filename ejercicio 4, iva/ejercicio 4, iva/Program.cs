/*
Ejercicio 4: Calcular el IVA del 15% y el total a pagar en base a la cantidad y el precio unitario de un producto.
decimal iva = subtotal * 0.15m;

Console.WriteLine($"IVA (15%): {iva:F2}");
Console.WriteLine($"Total a pagar: {total:F2}");

static void CalcularIVAyTotal(int cantidad, decimal precioUnitario)
}
{
    decimal total = subtotal + iva;

    Console.WriteLine($"Cantidad: {cantidad}");
    Console.WriteLine($"Precio unitario: {precioUnitario:F2}");
    Console.WriteLine($"Subtotal: {subtotal:F2}");

    decimal subtotal = cantidad * precioUnitario;
*/

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        do
        {
            Console.Clear();
            Console.WriteLine(new string('=', 20) + "\nIVA de un producto.\n" + new string('=', 20));

            string nombreProducto = LeerNombreProducto("Introduce el nombre del producto: ");
            double cantidad = Leercantidad("Introduce la cantidad: ");
            double precio = Leerprecio("Introduce el precio unitario en Córdobas: ");
            CalcularIVAyTotal(nombreProducto, cantidad, precio);

            Console.WriteLine("\n¿Quieres calcular otro producto? (s) para continuar, cualquier otra tecla para salir");
        }
        while (Console.ReadKey(true).KeyChar == 's');
    }

    // Subprograma que calcula y muestra el IVA y el total
    static void CalcularIVAyTotal(string nombreProducto, double cantidad, double precio) //1
    {
        Console.WriteLine($"\nProducto: {nombreProducto}");//2
        Console.WriteLine($"Cantidad: {cantidad}"); //2
        Console.WriteLine($"Precio unitario: {precio:F2} Córdobas");//2

        double subtotal = cantidad * precio; //3
        Console.WriteLine($"Subtotal: {subtotal:F2} Córdobas");

        double iva = subtotal * 0.15; //4
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"IVA (15%): {iva:F2} Córdobas");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Green;
        double total = subtotal + iva; //5
        Console.WriteLine($"Total a pagar: {total:F2} Córdobas");
        Console.ResetColor();
    }

    static string LeerNombreProducto(string mensaje)
    {
        string nombre;
        Console.Write(mensaje);
        
        while (true)
        {
            nombre = Console.ReadLine()?.Trim();
            
            if (string.IsNullOrEmpty(nombre))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("El nombre del producto no puede estar vacío. Por favor, ingresa un nombre: ");
                Console.ResetColor();
                continue;
            }
            
            if (nombre.Length > 50)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("El nombre es demasiado largo (máximo 50 caracteres). Ingresa un nombre más corto: ");
                Console.ResetColor();
                continue;
            }
            
            // Validar que solo contenga letras, espacios y algunos caracteres especiales comunes
            if (!Regex.IsMatch(nombre, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s\-,\.]+$"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("El nombre solo puede contener letras, ingresa un nombre válido: ");
                Console.ResetColor();
                continue;
            }
            
            break;
        }
        
        return nombre;
    }

    static double Leercantidad(string mensaje)
    {
        const double LIMITE_MAXIMO = 999;
        double cantidad;
        Console.Write(mensaje);
        while (true)
        {
            string entrada = Console.ReadLine();
            if (!double.TryParse(entrada, out cantidad))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Entrada inválida. Por favor, ingresa un número válido: ");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            if (double.IsInfinity(cantidad) || double.IsNaN(cantidad))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El valor es demasiado grande o inválido. Ingresa un número más pequeño.");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            if (cantidad <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("La cantidad debe ser mayor que cero.");
                Console.ResetColor();
                Console.Write("Introduce el valor nuevamente:");
                continue;
            }
            if (cantidad > LIMITE_MAXIMO)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"La cantidad no puede ser mayor que {LIMITE_MAXIMO:N0}.");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            break;
        }
        return cantidad;
    }

    static double Leerprecio(string mensaje)
    {
        const double LIMITE_MAXIMO = 99999;
        double precio;
        Console.Write(mensaje);
        while (true)
        {
            string entrada = Console.ReadLine();
            if (!double.TryParse(entrada, out precio))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Entrada inválida. Por favor, ingresa un número válido: ");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            if (double.IsInfinity(precio) || double.IsNaN(precio))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El valor es demasiado grande o inválido. Ingresa un número más pequeño.");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            if (precio <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El precio debe ser mayor que cero, aquí no regalamos nada.");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            if (precio > LIMITE_MAXIMO)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"El precio no puede ser mayor que {LIMITE_MAXIMO:N0}.");
                Console.ResetColor();
                Console.Write("\nIntroduce el valor nuevamente:");
                continue;
            }
            break;
        }
        return precio;
    }
}