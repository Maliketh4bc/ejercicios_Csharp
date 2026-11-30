using System;

class Program
{
    delegate double ConvertirTemperatura(double celsius);

    static void Main()
    {
        ConvertirTemperatura convertir = delegate(double celsius)
        {
            return celsius * 9 / 5 + 32;
        };

        foreach (double celsius in new[] { 0.0, 30.0 })
            Console.WriteLine($"{celsius}°C -> {convertir(celsius)}°F");
    }
}
