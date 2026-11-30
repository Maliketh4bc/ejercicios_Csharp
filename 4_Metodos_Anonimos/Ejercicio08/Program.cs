using System;

class Program
{
    delegate bool Operacion(int numero);

    static void Main()
    {
        Operacion esPar = delegate(int numero)
        {
            return numero % 2 == 0;
        };

        ProcesarNumero(4, esPar);
        ProcesarNumero(7, esPar);
    }

    static void ProcesarNumero(int numero, Operacion operacion)
    {
        Console.WriteLine($"El número {numero} es par: {operacion(numero)}");
    }
}
