using ConsoleApp1;


using System;
using System.Diagnostics;

class Kilometros
{
    private double distancia;

    public Kilometros(double km)
    {
        distancia = km;
    }

    public double ConvertirAMillas()
    {
        return distancia * 0.621371;
    }

    public double ObtenerValor()
    {
        return distancia;
    }
}

class Millas
{
    private double distancia;

    public Millas(double mi)
    {
        distancia = mi;
    }

    public double ConvertirAKilometros()
    {
        return distancia * 1.60934;
    }

    public double ObtenerValor()
    {
        return distancia;
    }
}

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
class Program
{
    static void Main()
    {
        Console.Write("Ingrese la distancia en kilómetros: ");
        double km = double.Parse(Console.ReadLine() ?? "0");
        Kilometros k = new Kilometros(km);
        double mi = k.ConvertirAMillas();
        Console.WriteLine($"{km} kilómetros son {mi} millas");

        Console.Write("Ingrese la distancia en millas: ");
        mi = double.Parse(Console.ReadLine() ?? "0");
        Millas m = new Millas(mi);
        km = m.ConvertirAKilometros();
        Console.WriteLine($"{mi} millas son {km} kilómetros");
    }

    private string GetDebuggerDisplay()
    {
        return ToString();
    }
}

