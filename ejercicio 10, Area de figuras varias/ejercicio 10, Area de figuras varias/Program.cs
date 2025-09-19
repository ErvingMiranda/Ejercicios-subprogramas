using System;
/* 10.	Mediante un menú de opciones calcular el área de un RECTÁNGULO, el área de un CIRCULO y el área de un TRAPECIO.
 Utiliza una función diferente para el cálculo de cada figura geométrica.*/
class Program
{
    public static void Main()
    {
        Console.WriteLine(new string('=', 65));
        Console.WriteLine("Calculadora de áreas de figuras (círculo, trapecio y rectángulo).");
        Console.WriteLine(new string('=', 65));

        while (true)
        {
            Console.WriteLine("\nMenú de opciones:");
            Console.WriteLine("1. Área de Rectángulo");
            Console.WriteLine("2. Área de Círculo");
            Console.WriteLine("3. Área de Trapecio");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción (1-4): ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CalcularRectangulo();
                    break;
                case "2":
                    CalcularCirculo();
                    break;
                case "3":
                    CalcularTrapecio();
                    break;
                case "4":
                    Console.WriteLine("Saliendo...");
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opción inválida. Intente de nuevo.");
                    Console.ResetColor();
                    break;
            }
        }
    }

    static void CalcularRectangulo()
    {
        double baseRect = LeerDatoPositivo("Ingrese la base del rectángulo: ");
        double alturaRect = LeerDatoPositivo("Ingrese la altura del rectángulo: ");
        double area = baseRect * alturaRect;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"El área del rectángulo es: {area:F2}"); // Formateo a 2 decimales
        Console.ResetColor();
    }

    static void CalcularCirculo()
    {
        double radio = LeerDatoPositivo("Ingrese el radio del círculo: ");
        double area = Math.PI * Math.Pow(radio, 2); //potencias
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"El área del círculo es: {area:F2}");
        Console.ResetColor();
    }

    static void CalcularTrapecio()
    {
        double baseMayor = LeerDatoPositivo("Ingrese la base mayor del trapecio: ");
        double baseMenor = LeerDatoPositivo("Ingrese la base menor del trapecio: ");
        double altura = LeerDatoPositivo("Ingrese la altura del trapecio: ");
        double area = ((baseMayor + baseMenor) * altura) / 2;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"El área del trapecio es: {area:F2}");
        Console.ResetColor();
    }

    static double LeerDatoPositivo(string mensaje)
    {
        double valor;
        do
        {
            Console.Write(mensaje);
            string entrada = Console.ReadLine();
            if (!double.TryParse(entrada, out valor) || valor <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Dato inválido. Debe ser un número positivo.");
                Console.ResetColor();
            }
        } while (valor <= 0);
        return valor;
    }
}