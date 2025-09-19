/*
12. Una tienda desea calcular el monto total de ventas realizadas en un día. 
Para ello, se necesita un programa que solicite al usuario:

- La cantidad de clientes atendidos durante el día.
- El monto de la compra realizada por cada cliente.
- El programa debe procesar cada monto ingresado y mostrar al final el total acumulado de ventas del día.

Restricción: 
- No se deben utilizar arreglos ni listas. Solo se debe usar una variable acumuladora y estructuras de control como bucles.
- Utilizar una función para validar monto y otra para validar clientes.
*/
using System;

class Program
{
    static void Main(string[] args)
    {
        bool reiniciar = true;

        while (reiniciar)
        {
            Console.Clear();
            Console.WriteLine("=== Cálculo de ventas diarias ===");

            int cantidadClientes = ValidarClientes();

            double totalVentas = 0;

            for (int i = 1; i <= cantidadClientes; i++)
            {
                Console.WriteLine($"\nCliente #{i}:");
                double montoCompra = ValidarMonto();
                totalVentas += montoCompra;
            }

            Console.WriteLine("\n================================");
            Console.WriteLine($"Total acumulado de ventas del día: {totalVentas:C2}");

            // Preguntar si se desea reiniciar
            while (true)
            {
                Console.Write("\n¿Desea validar otra contraseña? (s/n):");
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
    }

    // Validar la cantidad de clientes
    static int ValidarClientes()
    {
        int clientes;
        while (true)
        {
            Console.Write("Ingrese la cantidad de clientes atendidos: ");
            if (int.TryParse(Console.ReadLine(), out clientes) && clientes > 0)
            {
                return clientes;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Ingrese un número entero válido mayor que 0.");
                Console.ResetColor();
            }
        }
    }

    // Validar el monto de compra
    static double ValidarMonto()
    {
        double monto;
        while (true)
        {
            Console.Write("Ingrese el monto de la compra: ");
            if (double.TryParse(Console.ReadLine(), out monto) && monto >= 0)
            {
                return monto;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Ingrese un monto válido (número positivo).");
                Console.ResetColor();
            }
        }
    }
}
