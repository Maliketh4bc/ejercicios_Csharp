using System;

class SensorMonitoreo
{
    private readonly TimeSpan inicioPermitido = TimeSpan.FromHours(8);
    private readonly TimeSpan finPermitido = TimeSpan.FromHours(22);

    public event EventHandler<IntrusoEventArgs>? AlertaIntruso;

    public void ComprobarSensor(string nombre, bool abierto, DateTime horaDeteccion)
    {
        Console.WriteLine($"{horaDeteccion:HH:mm} - {nombre}: {(abierto ? "abierto" : "cerrado")}.");
        TimeSpan hora = horaDeteccion.TimeOfDay;
        if (abierto && (hora < inicioPermitido || hora >= finPermitido))
            AlertaIntruso?.Invoke(this, new IntrusoEventArgs(nombre, horaDeteccion));
    }
}
