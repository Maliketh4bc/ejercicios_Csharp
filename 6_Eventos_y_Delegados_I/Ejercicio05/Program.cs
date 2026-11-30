class Program
{
    static void Main()
    {
        MonitorEnergia monitor = new MonitorEnergia(6);
        ServicioNotificacion notificacion = new ServicioNotificacion();
        Dispositivo calefaccion = new Dispositivo("Calefacción", 2);
        Dispositivo ventilacion = new Dispositivo("Ventilación", 2);
        ServicioAjusteAutomatizado ajuste = new ServicioAjusteAutomatizado(calefaccion, ventilacion);

        monitor.ConsumoExcesivoDetectado += notificacion.NotificarConsumo;
        monitor.ConsumoExcesivoDetectado += ajuste.ReducirConsumo;

        monitor.RegistrarConsumo(calefaccion.Consumo + ventilacion.Consumo);
        calefaccion.AjustarConsumo(4);
        monitor.RegistrarConsumo(calefaccion.Consumo + ventilacion.Consumo);
        ventilacion.AjustarConsumo(4);
        monitor.RegistrarConsumo(calefaccion.Consumo + ventilacion.Consumo);
        monitor.RegistrarConsumo(calefaccion.Consumo + ventilacion.Consumo);
    }
}
