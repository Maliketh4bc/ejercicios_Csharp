using System;

class ServicioAlerta
{
    public void AvisarTemperaturaAlta(object? remitente, TemperaturaEventArgs datos)
    {
        Console.WriteLine($"Alerta: {datos.TemperaturaActual} °C supera el umbral de {datos.Umbral} °C.");
    }
}
