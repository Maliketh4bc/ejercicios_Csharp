using System;

class ServicioAjusteAutomatizado
{
    private readonly Dispositivo[] dispositivos;

    public ServicioAjusteAutomatizado(params Dispositivo[] dispositivos)
    {
        this.dispositivos = dispositivos;
    }

    public void ReducirConsumo(object? remitente, EnergiaEventArgs datos)
    {
        double proporcion = datos.Umbral / datos.ConsumoActual;
        foreach (Dispositivo dispositivo in dispositivos)
        {
            dispositivo.AjustarConsumo(dispositivo.Consumo * proporcion);
            Console.WriteLine($"{dispositivo.Nombre} ajustado a {dispositivo.Consumo:F2} kWh.");
        }
    }
}
