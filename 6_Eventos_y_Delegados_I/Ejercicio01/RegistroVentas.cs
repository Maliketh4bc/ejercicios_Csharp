using System;

class RegistroVentas
{
    public event EventHandler<VentaEventArgs>? VentaRealizada;

    public void ProcesarVenta(string producto, decimal precio)
    {
        VentaRealizada?.Invoke(this, new VentaEventArgs(producto, precio));
    }
}
