using System;

class MonitorEnergia
{
    public double Umbral { get; }
    public double ConsumoActual { get; private set; }

    public event EventHandler<EnergiaEventArgs>? ConsumoExcesivoDetectado;

    public MonitorEnergia(double umbral)
    {
        Umbral = umbral;
    }

    public void RegistrarConsumo(double consumo)
    {
        ConsumoActual = consumo;
        Console.WriteLine($"Consumo registrado: {ConsumoActual} kWh.");
        if (ConsumoActual > Umbral)
            ConsumoExcesivoDetectado?.Invoke(this, new EnergiaEventArgs(ConsumoActual, Umbral));
    }
}
