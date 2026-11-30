using System;
using System.Collections.Generic;

class Program
{
    delegate bool FiltroVehiculo(Vehiculo vehiculo);

    static void Main()
    {
        List<Vehiculo> lista = new List<Vehiculo>
        {
            new Vehiculo("Toyota", "Corolla", 2005),
            new Vehiculo("Ford", "Focus", 2010),
            new Vehiculo("Honda", "Civic", 2008)
        };

        FiltroVehiculo filtro = delegate(Vehiculo vehiculo)
        {
            return vehiculo.AnioFabricacion < 2010;
        };

        Console.WriteLine("Vehículos fabricados antes de 2010:");
        MostrarVehiculosAntiguos(lista, filtro);
    }

    static void MostrarVehiculosAntiguos(List<Vehiculo> lista, FiltroVehiculo filtro)
    {
        foreach (Vehiculo vehiculo in lista)
        {
            if (filtro(vehiculo))
                Console.WriteLine($"- {vehiculo.Marca} {vehiculo.Modelo} ({vehiculo.AnioFabricacion})");
        }
    }
}
