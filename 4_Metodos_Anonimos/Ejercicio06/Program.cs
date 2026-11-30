using System;

class Program
{
    delegate int CalcularFactorial(int numero);

    static void Main()
    {
        CalcularFactorial calcular = delegate(int numero)
        {
            if (numero < 0)
                throw new ArgumentOutOfRangeException(nameof(numero));

            int factorial = 1;
            for (int i = 2; i <= numero; i++)
                factorial = checked(factorial * i);

            return factorial;
        };

        foreach (int numero in new[] { 4, 6 })
            Console.WriteLine($"Factorial de {numero} es {calcular(numero)}");
    }
}
