using System;

class Program
{
    delegate bool VerificarPalindromo(string palabra);

    static void Main()
    {
        VerificarPalindromo comprobar = delegate(string palabra)
        {
            for (int i = 0; i < palabra.Length / 2; i++)
            {
                if (palabra[i] != palabra[palabra.Length - 1 - i])
                    return false;
            }

            return true;
        };

        foreach (string palabra in new[] { "radar", "puerta" })
            Console.WriteLine($"'{palabra}' es un palíndromo: {comprobar(palabra)}");
    }
}
