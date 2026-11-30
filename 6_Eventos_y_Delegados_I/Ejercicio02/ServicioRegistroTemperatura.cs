using System;

class ServicioRegistroTemperatura
{
    public void RegistrarTemperatura(object? remitente, TemperaturaEventArgs datos)
    {
        Console.WriteLine($"Registro: {datos.TemperaturaActual} °C (umbral: {datos.Umbral} °C).");
    }
}
