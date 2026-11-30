using System;

class Program
{
    delegate bool CompararLongitud(string primera, string segunda);

    static void Main()
    {
        CompararLongitud comparar = delegate(string primera, string segunda)
        {
            return primera.Length == segunda.Length;
        };

        string primera = "gato";
        string segunda = "perro";
        Console.WriteLine($"Las palabras '{primera}' y '{segunda}' tienen la misma longitud: {comparar(primera, segunda)}");
    }
}
