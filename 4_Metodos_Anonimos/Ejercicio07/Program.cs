using System;

class Program
{
    delegate int ContarCaracteres(string palabra);

    static void Main()
    {
        ContarCaracteres contar = delegate(string palabra)
        {
            return palabra.Length;
        };

        foreach (string palabra in new[] { "mundo", "programa" })
            Console.WriteLine($"La palabra '{palabra}' tiene {contar(palabra)} caracteres");
    }
}
