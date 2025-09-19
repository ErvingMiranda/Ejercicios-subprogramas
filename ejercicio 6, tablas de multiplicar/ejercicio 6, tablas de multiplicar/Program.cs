using System;
/*6.	Desarrolla un procedimiento en C# que solicite al usuario ingresar dos datos:
Un número entero, del cual se desea generar la tabla de multiplicar.
Un número límite, que indicará hasta qué número se debe multiplicar.
El procedimiento debe mostrar en pantalla la tabla de multiplicar del número ingresado, desde el 1 hasta el límite indicado por el usuario.
*/
class Program
{
    static void Main()
    {
        Console.WriteLine(new string('=', 35) + "\nGenerador de tablas de multiplicar.\n" + new string('=', 35));

        int numero = LeerEntero("Ingrese el número para la tabla de multiplicar:");
        int limite = LeerEntero("Ingrese el límite hasta donde multiplicar:", minValor: 1);

        Console.WriteLine($"\nTabla de multiplicar del {numero} hasta el {limite}:\n");

        Console.WriteLine(new string('-', 12));
        for (int i = 1; i <= limite; i++)

        {
            
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"{numero} x {i} = {numero * i}");
            Console.ResetColor();
        }
        Console.WriteLine(new string('-', 12));
    }

    // Función para leer y validar un entero, opcionalmente con un valor mínimo
    static int LeerEntero(string mensaje, int minValor = int.MinValue)
    {
        int valor;
        while (true)
        {
            Console.Write(mensaje + " ");
            if (int.TryParse(Console.ReadLine(), out valor) && valor >= minValor)
            {
                return valor;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Entrada inválida. Debe ingresar un número entero{(minValor > int.MinValue ? $" mayor o igual a {minValor}" : "")}.");
            Console.ResetColor();
        }
    }
}