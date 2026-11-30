using System;

class VentaEventArgs : EventArgs
{
    public string Producto { get; }
    public decimal Precio { get; }

    public VentaEventArgs(string producto, decimal precio)
    {
        Producto = producto;
        Precio = precio;
    }
}
