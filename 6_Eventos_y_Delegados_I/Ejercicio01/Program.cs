class Program
{
    static void Main()
    {
        RegistroVentas ventas = new RegistroVentas();
        ServicioRegistro registro = new ServicioRegistro();
        ServicioNotificacion notificacion = new ServicioNotificacion();

        ventas.VentaRealizada += registro.RegistrarVenta;
        ventas.VentaRealizada += notificacion.EnviarNotificacionVenta;

        ventas.ProcesarVenta("Teclado", 24.95m);
        ventas.ProcesarVenta("Ratón", 15.50m);
    }
}
