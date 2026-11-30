using System;

class Program
{
    delegate bool EsMayorQueDiez(int numero);

    static void Main()
    {
        EsMayorQueDiez comparar = delegate(int numero)
        {
            return numero > 10;
        };

        foreach (int numero in new[] { 8, 15 })
            Console.WriteLine($"{numero} es mayor que 10: {comparar(numero)}");
    }
}
