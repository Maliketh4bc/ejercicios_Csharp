using System;
using System.IO;

class ServicioRegistro
{
    public void RegistrarVenta(object? remitente, VentaEventArgs datos)
    {
        File.AppendAllText("ventas.txt", $"{datos.Producto} - {datos.Precio:F2} €{Environment.NewLine}");
    }
}
