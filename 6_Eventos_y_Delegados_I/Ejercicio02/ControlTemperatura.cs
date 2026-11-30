using System;

class ControlTemperatura
{
    private readonly double umbral;

    public event EventHandler<TemperaturaEventArgs>? TemperaturaAlta;

    public ControlTemperatura(double umbral)
    {
        this.umbral = umbral;
    }

    public void MedirTemperatura(double temperatura)
    {
        Console.WriteLine($"Temperatura medida: {temperatura} °C.");
        if (temperatura > umbral)
            TemperaturaAlta?.Invoke(this, new TemperaturaEventArgs(temperatura, umbral));
    }
}
