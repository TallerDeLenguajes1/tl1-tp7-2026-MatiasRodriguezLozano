


namespace SisPersonal;

public enum Cargos
{
    Auxiliar,
    Administrativo,
    Ingeniero,
    Especialista,
    Investigador
}

public class Empleado
{
    private string nombre = "";
    private string apellido = "";
    private DateTime fechaNacimiento;
    private char estadoCivil;
    private DateTime fechaIngreso;
    private double sueldoBasico;
    private Cargos cargo;

    public string Nombre
    {
        get => nombre;
        set => nombre = value;
    }

    public string Apellido
    {
        get => apellido;
        set => apellido = value;
    }

    public DateTime FechaNacimiento
    {
        get => fechaNacimiento;
        set => fechaNacimiento = value;
    }

    public char EstadoCivil
    {
        get => estadoCivil;
        set => estadoCivil = value;
    }

    public DateTime FechaIngreso
    {
        get => fechaIngreso;
        set => fechaIngreso = value;
    }

    public double SueldoBasico
    {
        get => sueldoBasico;
        set => sueldoBasico = value;
    }

    public Cargos Cargo
    {
        get => cargo;
        set => cargo = value;
    }

    public int CalcularEdad()
    {
        DateTime hoy = DateTime.Today;

        int edad = hoy.Year - fechaNacimiento.Year;

        if (fechaNacimiento.Date > hoy.AddYears(-edad))
        {
            edad--;
        }

        return edad;
    }

    public int CalcularAntiguedad()
    {
        DateTime hoy = DateTime.Today;

        int antiguedad = hoy.Year - fechaIngreso.Year;

        if (fechaIngreso.Date > hoy.AddYears(-antiguedad))
        {
            antiguedad--;
        }

        return antiguedad;
    }

    public int CalcularAniosParaJubilarse()
    {
        int edad = CalcularEdad();
        int aniosRestantes = 65 - edad;

        if (aniosRestantes < 0)
        {
            aniosRestantes = 0;
        }

        return aniosRestantes;
    }

    public double CalcularSalario()
    {
        int antiguedad = CalcularAntiguedad();

        double porcentajeAntiguedad;

        if (antiguedad <= 20)
        {
            porcentajeAntiguedad = antiguedad * 0.01;
        }
        else
        {
            porcentajeAntiguedad = 0.25;
        }

        double adicional = sueldoBasico * porcentajeAntiguedad;

        if (cargo == Cargos.Ingeniero || cargo == Cargos.Especialista)
        {
            adicional *= 1.50;
        }

        if (estadoCivil == 'C' || estadoCivil == 'c')
        {
            adicional += 150000;
        }

        double salario = sueldoBasico + adicional;

        return salario;
    }
}