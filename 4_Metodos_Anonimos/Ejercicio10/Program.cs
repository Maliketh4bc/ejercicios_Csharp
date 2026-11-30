using System;
using System.Collections.Generic;

class Program
{
    delegate bool FiltroEmpleado(Empleado empleado);

    static void Main()
    {
        List<Empleado> lista = new List<Empleado>
        {
            new Empleado("Ana", 35),
            new Empleado("Marta", 30),
            new Empleado("Luis", 42)
        };

        FiltroEmpleado filtro = delegate(Empleado empleado)
        {
            return empleado.Edad > 30;
        };

        Console.WriteLine("Empleados mayores de 30 años:");
        FiltrarEmpleados(lista, filtro);
    }

    static void FiltrarEmpleados(List<Empleado> lista, FiltroEmpleado filtro)
    {
        foreach (Empleado empleado in lista)
        {
            if (filtro(empleado))
                Console.WriteLine($"- {empleado.Nombre} (Edad: {empleado.Edad})");
        }
    }
}
