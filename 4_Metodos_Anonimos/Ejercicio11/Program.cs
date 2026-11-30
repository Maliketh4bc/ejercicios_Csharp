using System;
using System.Collections.Generic;

class Program
{
    delegate bool FiltroLibros(Libro libro);

    static void Main()
    {
        List<Libro> lista = new List<Libro>
        {
            new Libro("El Hobbit", "Ficción"),
            new Libro("Cosmos", "Ciencia"),
            new Libro("Harry Potter", "Ficción")
        };

        FiltroLibros filtro = delegate(Libro libro)
        {
            return libro.Categoria == "Ficción";
        };

        Console.WriteLine("Libros de la categoría Ficción:");
        MostrarLibrosPorCategoria(lista, filtro);
    }

    static void MostrarLibrosPorCategoria(List<Libro> lista, FiltroLibros filtro)
    {
        foreach (Libro libro in lista)
        {
            if (filtro(libro))
                Console.WriteLine($"- {libro.Titulo}");
        }
    }
}
