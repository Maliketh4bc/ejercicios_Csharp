using System;

class ServicioAlarma
{
    public bool Activa { get; private set; }

    public void ActivarAlarma(object? remitente, IntrusoEventArgs datos)
    {
        Activa = true;
        Console.WriteLine($"Alarma activada: {datos.NombreSensor}, {datos.HoraDeteccion:HH:mm}.");
    }
}
