using System;

class ServicioNotificacion
{
    public void NotificarConsumo(object? remitente, EnergiaEventArgs datos)
    {
        Console.WriteLine($"Aviso: {datos.ConsumoActual} kWh supera el umbral de {datos.Umbral} kWh.");
    }
}
