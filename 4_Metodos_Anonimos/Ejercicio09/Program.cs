using System;
using System.Collections.Generic;

class Program
{
    delegate bool Filtro(Producto producto);

    static void Main()
    {
        List<Producto> lista = new List<Producto>
        {
            new Producto("Televisor", 10),
            new Producto("Radio", 5),
            new Producto("Refrigerador", 7)
        };

        Filtro filtro = delegate(Producto producto)
        {
            return producto.Cantidad > 5;
        };

        Console.WriteLine("Productos con cantidad mayor a 5:");
        MostrarProductosFiltrados(lista, filtro);
    }

    static void MostrarProductosFiltrados(List<Producto> lista, Filtro filtro)
    {
        foreach (Producto producto in lista)
        {
            if (filtro(producto))
                Console.WriteLine($"- {producto.Nombre} (Cantidad: {producto.Cantidad})");
        }
    }
}
