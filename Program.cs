using EspacioCalculadora;

Calculadora calculadora = new Calculadora();

bool continuar = true;

while (continuar)
{
    Console.WriteLine("========== CALCULADORA ==========");
    Console.WriteLine($"Resultado actual: {calculadora.Resultado}");
    Console.WriteLine("1. Sumar");
    Console.WriteLine("2. Restar");
    Console.WriteLine("3. Multiplicar");
    Console.WriteLine("4. Dividir");
    Console.WriteLine("5. Limpiar");
    Console.WriteLine("0. Salir");
    Console.Write("Ingrese una opción: ");

    string opcionTexto = Console.ReadLine();

    if (!int.TryParse(opcionTexto, out int opcion))
    {
        Console.WriteLine("Debe ingresar una opción válida.");
        Console.WriteLine();
        continue;
    }

    double numero;

    switch (opcion)
    {
        case 1:
            Console.Write("Ingrese el número a sumar: ");

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Ingrese un número válido: ");
            }

            calculadora.Sumar(numero);
            break;

        case 2:
            Console.Write("Ingrese el número a restar: ");

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Ingrese un número válido: ");
            }

            calculadora.Restar(numero);
            break;

        case 3:
            Console.Write("Ingrese el número a multiplicar: ");

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Ingrese un número válido: ");
            }

            calculadora.Multiplicar(numero);
            break;

        case 4:
            Console.Write("Ingrese el número a dividir: ");

            while (!double.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Ingrese un número válido: ");
            }

            calculadora.Dividir(numero);
            break;

        case 5:
            calculadora.Limpiar();
            Console.WriteLine("Resultado limpiado.");
            break;

        case 0:
            continuar = false;
            Console.WriteLine("Programa finalizado.");
            break;

        default:
            Console.WriteLine("La opción ingresada no existe.");
            break;
    }

    Console.WriteLine();
}