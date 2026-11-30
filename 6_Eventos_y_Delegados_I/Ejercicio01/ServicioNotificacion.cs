using System;

class ServicioNotificacion
{
    public void EnviarNotificacionVenta(object? remitente, VentaEventArgs datos)
    {
        Console.WriteLine($"Venta realizada: {datos.Producto} por {datos.Precio:F2} €.");
    }
}
