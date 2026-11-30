using System;

class Program
{
    delegate int Multiplicar(int primero, int segundo);

    static void Main()
    {
        Multiplicar multiplicar = delegate(int primero, int segundo)
        {
            return primero * segundo;
        };

        foreach ((int primero, int segundo) in new[] { (4, 3), (7, 5) })
            Console.WriteLine($"{primero} * {segundo} = {multiplicar(primero, segundo)}");
    }
}
