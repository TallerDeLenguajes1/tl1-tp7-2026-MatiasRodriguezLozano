using SisPersonal;

class Principal
{
    static void Main()
    {
        Empleado[] empleados = new Empleado[3];

        for (int i = 0; i < empleados.Length; i++)
        {
            Console.WriteLine($"========== CARGA DEL EMPLEADO {i + 1} ==========");

            empleados[i] = new Empleado();

            empleados[i].Nombre = LeerTexto("Ingrese el nombre: ");
            empleados[i].Apellido = LeerTexto("Ingrese el apellido: ");
            empleados[i].FechaNacimiento = LeerFecha("Ingrese la fecha de nacimiento (dd/mm/aaaa): ");
            empleados[i].EstadoCivil = LeerEstadoCivil("Ingrese el estado civil (C = casado, S = soltero): ");
            empleados[i].FechaIngreso = LeerFecha("Ingrese la fecha de ingreso a la empresa (dd/mm/aaaa): ");
            empleados[i].SueldoBasico = LeerDouble("Ingrese el sueldo básico: ");
            empleados[i].Cargo = LeerCargo();

            Console.WriteLine();
        }

        double montoTotalSalarios = 0;

        for (int i = 0; i < empleados.Length; i++)
        {
            montoTotalSalarios += empleados[i].CalcularSalario();
        }

        Empleado empleadoMasProximoAJubilarse = empleados[0];

        for (int i = 1; i < empleados.Length; i++)
        {
            if (empleados[i].CalcularAniosParaJubilarse() < empleadoMasProximoAJubilarse.CalcularAniosParaJubilarse())
            {
                empleadoMasProximoAJubilarse = empleados[i];
            }
        }

        Console.WriteLine("========== MONTO TOTAL EN SALARIOS ==========");
        Console.WriteLine($"Monto total: ${montoTotalSalarios}");

        Console.WriteLine();

        Console.WriteLine("========== EMPLEADO MÁS PRÓXIMO A JUBILARSE ==========");
        MostrarEmpleado(empleadoMasProximoAJubilarse);
    }

    static string LeerTexto(string mensaje)
    {
        string texto;

        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(texto))
            {
                Console.WriteLine("El texto no puede estar vacío.");
            }

        } while (string.IsNullOrWhiteSpace(texto));

        return texto;
    }

    static DateTime LeerFecha(string mensaje)
    {
        DateTime fecha;

        Console.Write(mensaje);

        while (!DateTime.TryParse(Console.ReadLine(), out fecha))
        {
            Console.Write("Fecha inválida. Ingrese nuevamente la fecha: ");
        }

        return fecha;
    }

    static char LeerEstadoCivil(string mensaje)
    {
        char estadoCivil;

        Console.Write(mensaje);

        while (!char.TryParse(Console.ReadLine(), out estadoCivil) ||
              (estadoCivil != 'C' && estadoCivil != 'c' && estadoCivil != 'S' && estadoCivil != 's'))
        {
            Console.Write("Estado civil inválido. Ingrese C para casado o S para soltero: ");
        }

        return estadoCivil;
    }

    static double LeerDouble(string mensaje)
    {
        double numero;

        Console.Write(mensaje);

        while (!double.TryParse(Console.ReadLine(), out numero) || numero < 0)
        {
            Console.Write("Número inválido. Ingrese nuevamente: ");
        }

        return numero;
    }

    static Cargos LeerCargo()
    {
        int opcion;

        Console.WriteLine("Seleccione el cargo:");
        Console.WriteLine("0. Auxiliar");
        Console.WriteLine("1. Administrativo");
        Console.WriteLine("2. Ingeniero");
        Console.WriteLine("3. Especialista");
        Console.WriteLine("4. Investigador");
        Console.Write("Ingrese una opción: ");

        while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 0 || opcion > 4)
        {
            Console.Write("Opción inválida. Ingrese un número entre 0 y 4: ");
        }

        return (Cargos)opcion;
    }

    static void MostrarEmpleado(Empleado empleado)
    {
        Console.WriteLine($"Nombre: {empleado.Nombre}");
        Console.WriteLine($"Apellido: {empleado.Apellido}");
        Console.WriteLine($"Fecha de nacimiento: {empleado.FechaNacimiento.ToShortDateString()}");
        Console.WriteLine($"Edad: {empleado.CalcularEdad()} años");
        Console.WriteLine($"Estado civil: {empleado.EstadoCivil}");
        Console.WriteLine($"Fecha de ingreso: {empleado.FechaIngreso.ToShortDateString()}");
        Console.WriteLine($"Antigüedad: {empleado.CalcularAntiguedad()} años");
        Console.WriteLine($"Años para jubilarse: {empleado.CalcularAniosParaJubilarse()}");
        Console.WriteLine($"Sueldo básico: ${empleado.SueldoBasico}");
        Console.WriteLine($"Cargo: {empleado.Cargo}");
        Console.WriteLine($"Salario: ${empleado.CalcularSalario()}");
    }
}